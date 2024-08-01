using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Polly.CircuitBreaker;

namespace ConsoleAppUtil.PollyRetry;

public class PollyRetryExecutable(HttpClient httpClient) : IExecutable
{
    public string ComponentName => Constants.ComponentName.PollyRetry;
    
    public async Task ExecuteAsync()
    {
        // var client = httpClientFactory.CreateClient(nameof(PollyRetryExecutable));
        httpClient.BaseAddress = new Uri("http://localhost:3000");

        try
        {
            var response = await httpClient.GetAsync("/api/test-retry");
        
            Console.WriteLine($"Requisição {response.RequestMessage!.Method} {response.RequestMessage.RequestUri!.AbsoluteUri} concluida com status code {response.StatusCode}");
        
            var json = await response.Content.ReadFromJsonAsync<JsonNode>();

            Console.WriteLine(json?.ToJson());
        }
        catch (BrokenCircuitException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}