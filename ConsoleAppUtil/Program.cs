using Bogus;
using Microsoft.Data.SqlClient;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

/*
DELETE FROM Trf_DistributedCache
DELETE FROM Trf_UserPreferences
DELETE FROM Trf_UserNotifications
DELETE FROM Trf_ReportsV2_Generated

DELETE FROM Trf_Resources

DELETE FROM Trf_DacEntries
WHERE ResourceIdString NOT IN (
    SELECT Id FROM Trf_Resources
)

SELECT Id, [Type], CreationTime FROM Trf_Resources 
*/

namespace ConsoleAppUtil;

public static class Program
{
    private const string Token = "";

    private static readonly string[] s_resourceTypes = ["report", "pivot-table", "data-grid"];
    private static readonly string[] s_tags = ["Financeiro", "Orçamento de gente", "Recursos Humanos", "Vendas", "Compras"];
    private static readonly Faker s_faker = new(locale: "pt_BR");
    private static readonly JsonSerializerOptions s_options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public static async Task Main(string[] args)
    {
        await CreateResourceAsync();
        await SetRandomCreationTimeAsync();
        await BindTagAsync();
    }

    private static async Task SetRandomCreationTimeAsync()
    {
        var resources = await GetResourcesAsync();

        await using var connection = new SqlConnection("Data Source=(localdb)\\mssqllocaldb;Initial Catalog=smart_view_dev;User Id=sa;Password=admin;Encrypt=false;");
        await connection.OpenAsync();

        foreach (var resource in resources)
        {
            var randomCreationTime = s_faker.Date.Between(resource.CreationTime.AddDays(-50), resource.CreationTime);
            await using var updateCmd = connection.CreateCommand();
            updateCmd.CommandText = "UPDATE Trf_Resources SET CreationTime = @CreationTime WHERE Id = @Id";
            updateCmd.Parameters.AddWithValue("@CreationTime", randomCreationTime);
            updateCmd.Parameters.AddWithValue("@Id", resource.CreationTime);
            await updateCmd.ExecuteNonQueryAsync();
        }

        await connection.CloseAsync();
    }

    private static async Task CreateResourceAsync()
    {
        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:7027"),
            DefaultRequestHeaders =
            {
                Authorization = new AuthenticationHeaderValue("Bearer", Token),
                UserAgent = { new ProductInfoHeaderValue("ConsoleAppUtil", "1.0.0") }
            }
        };

        IEnumerable<Task<HttpResponseMessage>> tasks = Enumerable.Range(0, 60).Select((_) =>
        {
            var url = $"api/resources/{s_faker.PickRandom(s_resourceTypes)}";

            var body = new Faker<Resource>()
                .RuleFor(x => x.DisplayName, f => f.Lorem.Sentence(wordCount: Random.Shared.Next(3, 6)))
                .RuleFor(x => x.Description, f => f.Lorem.Paragraphs(1))
                .Generate();

            return httpClient.PostAsJsonAsync(url, body, options: s_options);
        });

        await Task.WhenAll(tasks);
    }

    private static async Task BindTagAsync()
    {
        var resources = await GetResourcesAsync();

        using var httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:7027"),
            DefaultRequestHeaders =
            {
                Authorization = new AuthenticationHeaderValue("Bearer", Token),
                UserAgent = { new ProductInfoHeaderValue("ConsoleAppUtil", "1.0.0") }
            }
        };

        List<Task<HttpResponseMessage>> tasks = [];

        foreach (var resource in resources)
        {
            var url = $"api/resources/{resource.Type}/{resource.Id}/tag";
            await httpClient.PatchAsJsonAsync(url, s_faker.PickRandom(s_tags));
        }
    }

    private static async Task<IEnumerable<Resource>> GetResourcesAsync()
    {
        await using var connection = new SqlConnection("Data Source=(localdb)\\mssqllocaldb;Initial Catalog=smart_view_dev;User Id=sa;Password=admin;Encrypt=false;");
        await connection.OpenAsync();

        await using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, [Type], DisplayName, Description, CreationTime FROM Trf_Resources";
        
        var resources = new List<Resource>();

        await using var reader = await cmd.ExecuteReaderAsync();
        
        while(await reader.ReadAsync())
        {
            var item = new Resource
            {
                Id = reader.GetGuid(0),
                Type = reader.GetString(1),
                DisplayName = reader.GetString(2),
                Description = reader.GetString(3),
                CreationTime = reader.GetDateTime(4)
            };

            resources.Add(item);
        }

        await reader.CloseAsync();

        return resources;
    }
}

public record Resource
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public required string DisplayName { get; init; }
    public required string Description { get; init; }
    public DateTime CreationTime { get; set; }
    public string? Tag { get; set; }
}