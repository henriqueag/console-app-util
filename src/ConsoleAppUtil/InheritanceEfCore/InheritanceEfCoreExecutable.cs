using Microsoft.EntityFrameworkCore;

namespace ConsoleAppUtil.InheritanceEfCore;

public class InheritanceEfCoreExecutable : IExecutable
{
    private readonly InheritanceEfCoreDbContext _context = new InheritanceEfCoreDbContextFactory().Context;

    public string ComponentName => Constants.ComponentName.InheritanceEfCore;
    
    public async Task ExecuteAsync()
    {
        await Seed();

        var connectors = await _context.Connectors
            .Where(x => x.Type == "Native")
            .Cast<NativeConnector>()
            .ToListAsync();

        foreach (var connector in connectors)
        {
            Console.WriteLine(connector);
        }
    }
    
    

    private async Task Seed()
    {
        Connector native1 = new NativeConnector { Id = 1, DisplayName = "Native 1", Uri = new Uri("http://localhost/native1") };
        Connector native2 = new NativeConnector { Id = 2, DisplayName = "Native 2", Uri = new Uri("http://localhost/native2") };
        Connector native3 = new NativeConnector { Id = 3, DisplayName = "Native 3", Uri = new Uri("http://localhost/native3") };
        Connector json1 = new JsonConnector { Id = 5, DisplayName = "Json 1", Data = new Dictionary<string, object>() };
        Connector json2 = new JsonConnector { Id = 6, DisplayName = "Json 2", Data = new Dictionary<string, object>() };

        await _context.AddRangeAsync([native1, native2, native3, json1, json2]);
        await _context.SaveChangesAsync();
    }
}