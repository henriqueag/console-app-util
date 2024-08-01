using ConsoleAppUtil.BusinessObject;
using ConsoleAppUtil.InheritanceEfCore;
using ConsoleAppUtil.PollyRetry;
using Microsoft.Extensions.DependencyInjection;
using Polly;
using Polly.Extensions.Http;

namespace ConsoleAppUtil;

public static class Program
{
    private static IServiceProvider Services => ConfigureServices();

    public static void Main()
    {
        do
        {
            try
            {
                Console.WriteLine("\nSelecione uma opção:");
                foreach (var item in Constants.Components)
                {
                    Console.WriteLine($"{item.Key} - {item.Value}");
                }
                Console.Write("\nOpção: ");

                var componentId = int.Parse(Console.ReadLine() ?? string.Empty);
                var componentName = Constants.Components[componentId];

                Console.WriteLine();

                GetService<IEnumerable<IExecutable>>()
                    .First(x => x.ComponentName == componentName)
                    .ExecuteAsync()
                    .GetAwaiter().GetResult();
            }
            catch (FormatException) 
            {
                Console.WriteLine("\nOpção inválida");
                Console.WriteLine("Aperte qualquer tecla...\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n{ex.Message}\n");
            }
        }
        while (Console.ReadKey().Key != ConsoleKey.Escape);
    }

    private static T GetService<T>() where T : class => Services.GetRequiredService<T>();

    private static ServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        services.AddHttpClient<IExecutable, PollyRetryExecutable>(nameof(PollyRetryExecutable))
            .AddTransientHttpErrorPolicy(
                configurePolicy =>
                {
                    configurePolicy.OrResult(response =>
                    {
                        Console.WriteLine("Nova tentativa {0} {1}", response.RequestMessage.Method, response.RequestMessage.RequestUri.AbsoluteUri);
                        return !response.IsSuccessStatusCode;
                    });
                    return configurePolicy.WaitAndRetryAsync(5, retryAttempt =>
                    {
                        var timespan = TimeSpan.FromSeconds(Math.Pow(2, retryAttempt));
                        Console.WriteLine("OnRetry, Attempt: {0}, TimeSpan: {1}", retryAttempt, timespan);
                        
                        return TimeSpan.Zero;
                    });
                });

        services.AddTransient<IExecutable, InheritanceEfCoreExecutable>();
        services.AddTransient<IExecutable, BusinessObjectExecutable>();
        
        return services.BuildServiceProvider();
    }
}