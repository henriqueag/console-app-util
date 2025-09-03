using System.Text.Json;

namespace ConsoleAppUtil.Filter;

public class ResourceFileWatcher : IDisposable
{
    private static readonly JsonSerializerOptions s_jsonSerializerOptions = new()
    {
        Converters = { new ObjectToInferredTypesConverter() }
    };
    
    private readonly FileSystemWatcher _watcher;
    private readonly string _resourcePath;
    
    public event EventHandler? FilterChanged;

    public ResourceFileWatcher()
    {
        _resourcePath = Path.Combine(AppContext.BaseDirectory, @"Filter\Resources");
        
        _watcher = new FileSystemWatcher(_resourcePath) 
        { 
            EnableRaisingEvents = true,
            NotifyFilter = NotifyFilters.LastWrite,
            IncludeSubdirectories = false
        };
        
        // Carregamento inicial
        _ = Task.Run(InitializeAsync);
        
        _watcher.Changed += OnChanged;
    }
    
    private async Task InitializeAsync()
    {
        await OnSchemaChangedAsync(Path.Combine(_resourcePath, "schema.json"));
        await OnFilterChangedAsync(Path.Combine(_resourcePath, "filter.json"));
    }

    private void OnChanged(object sender, FileSystemEventArgs args)
    {
        Task.Delay(100).GetAwaiter().GetResult();
        
        if (args.FullPath.EndsWith("schema.json")) 
            OnSchemaChangedAsync(args.FullPath).GetAwaiter().GetResult();
        if (args.FullPath.EndsWith("filter.json")) 
            OnFilterChangedAsync(args.FullPath).GetAwaiter().GetResult();
    }

    private static async Task OnSchemaChangedAsync(string fullPath)
    {
        try
        {
            await using var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            ResourceDataRepository.Schema = (await JsonSerializer.DeserializeAsync<Schema>(fileStream, s_jsonSerializerOptions))!;
            Console.WriteLine("Schema recarregado com sucesso.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Falha ao carregar schema. {ex.Message}");
        }
    }
    
    private async Task OnFilterChangedAsync(string fullPath)
    {
        try
        {
            await using var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            ResourceDataRepository.Filter = (await JsonSerializer.DeserializeAsync<FilterRequest>(fileStream, s_jsonSerializerOptions))!;
            FilterChanged?.Invoke(null, null!);
            Console.WriteLine("Filter recarregado com sucesso.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Falha ao carregar filter. {ex.Message}");
        }
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        _watcher.Dispose();
    }
}