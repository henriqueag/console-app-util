using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ConsoleAppUtil.TcpServer;

public class TcpServerExecutable(ILogger<TcpServerExecutable> logger) : IExecutable, IDisposable
{
    public string ComponentName => Constants.ComponentName.TcpServer;

    private TcpListener _listener = null!;
    
    public async Task ExecuteAsync()
    {
        _listener = new TcpListener(IPAddress.Any, 5556);
        _listener.Start();

        while (true)
        {
            var client = await _listener.AcceptTcpClientAsync();
            var networkStream = client.GetStream();

            var message = "Hello, i'm tcp server in C#"u8.ToArray();
            await networkStream.WriteAsync(message);

            while (client.Connected)
            {
                var buffer = new Memory<byte>();
                _ = await networkStream.ReadAsync(buffer);
                logger.LogInformation(
                    "Lendo a mensagem recebida do client tcp: {Message}", 
                    Encoding.UTF8.GetString(buffer.ToArray()));
            }
        }
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        _listener.Dispose();
    }
}