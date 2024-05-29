using System.Net.Sockets;
using System.Text;

namespace TcpWorkerService;

public class TcpClientWorker(IConfiguration configuration, ILogger<TcpClientWorker> logger) : BackgroundService
{
    private TcpClient? _client;
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                _client = new TcpClient(configuration["TcpServerSettings:Ip"]!, int.Parse(configuration["TcpServerSettings:Port"]!));
                
                var message = $"Número aleatório enviado: {Random.Shared.Next()}";
                await _client.Client.SendAsync(Encoding.UTF8.GetBytes(message), stoppingToken);
                
                await Task.Delay(3000, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "A conexão TCP não foi estabelecida com o servidor");
            }
            finally
            {
                _client?.Close();
            }
        }
    }
}