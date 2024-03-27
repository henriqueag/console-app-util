using ConsoleAppUtil.OrderedFilter;
using ConsoleAppUtil.Recursion;
using ConsoleAppUtil.TaskWhenAll;
using ConsoleAppUtil.Validation;
using Microsoft.Extensions.DependencyInjection;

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
        return new ServiceCollection()
            .AddSingleton<IExecutable, RecursionExecutable>()
            .AddSingleton<IExecutable, OrderedFilterExecutable>()
            .AddSingleton<IExecutable, ValidationExecutable>()
            .AddSingleton<IExecutable, TaskWaitAllExecutable>()
            .BuildServiceProvider();
    }
}