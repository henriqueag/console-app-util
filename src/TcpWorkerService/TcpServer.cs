using System.Net;
using System.Net.Sockets;
using System.Text;

namespace TcpWorkerService;

public class TcpServer(IConfiguration configuration, ILogger<TcpServer> logger) : BackgroundService
{
    private TcpListener? _listener;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            var ipEndPoint = IPEndPoint.Parse($"{configuration["TcpServerSettings:Ip"]}:{configuration["TcpServerSettings:Port"]}");
            _listener = new TcpListener(ipEndPoint);
            _listener.Start();

            logger.LogInformation("O servidor está aguardando solicitações dos clientes");

            while (!stoppingToken.IsCancellationRequested)
            {
                using var client = await _listener.AcceptTcpClientAsync(stoppingToken);
                await Task.Run(() => HandleClientAsync(client, stoppingToken), stoppingToken);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro: {Error}", ex.Message);
        }
        finally
        {
            _listener?.Stop();
            _listener?.Dispose();
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken stoppingToken)
    {
        logger.LogInformation("Cliente conectado");

        try
        {
            await using var networkStream = client.GetStream();
            await using var memoryStream = new MemoryStream();
            var buffer = new byte[1_024];
            int bytesRead;
            
            while ((bytesRead = await networkStream.ReadAsync(buffer, stoppingToken)) > 0)
            {
                await memoryStream.WriteAsync(buffer.AsMemory(0, bytesRead), stoppingToken);
            }
            
            var request = Encoding.UTF8.GetString(memoryStream.ToArray());
            logger.LogInformation("Recebido: {Request}", request);
            
            await networkStream.WriteAsync("Resposta enviada"u8.ToArray(), stoppingToken);
            logger.LogInformation("Resposta enviada");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro no cliente: {Error}", ex.Message);
        }
        finally
        {
            client.Close();
            logger.LogInformation("Cliente desconectado");
        }
    }
}