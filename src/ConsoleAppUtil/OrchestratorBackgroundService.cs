namespace ConsoleAppUtil;

public class OrchestratorBackgroundService(IServiceProvider services) : BackgroundService 
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        WriteMenuOptions();
        
        var key = Console.ReadKey().Key;
        while (key != ConsoleKey.Escape)
        {
            try
            {
                string? option;
                while ((option = GetSelectedOptions()) == null)
                {
                    option = GetSelectedOptions();
                    if (option != null) break;
                }

                if (option == Constants.ComponentName.Exit)
                {
                    Environment.Exit(0);
                }
                
                var service = services.GetKeyedService<IExecutable>(option)!;

                Console.WriteLine("".PadLeft(60, '-'));
                Console.WriteLine("Execução do serviço {0}", service.GetType().Name);
                Console.WriteLine("".PadLeft(60, '-'));
                Console.WriteLine();

                await service.ExecuteAsync();

                Console.WriteLine();
                Console.WriteLine("".PadLeft(60, '-'));
                Console.WriteLine("Fim da execução do serviço {0}", service.GetType().Name);
                Console.WriteLine("".PadLeft(60, '-'));
                
                key = Console.ReadKey().Key;
                Console.Clear();
                WriteMenuOptions();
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
    }

    private static void WriteMenuOptions()
    {
        Console.WriteLine("\nSelecione uma opção:");
        for (var i = 0; i < Constants.Components.Length; i++)
        {
            Console.WriteLine($"{i} - {Constants.Components[i]}");
        }
        Console.Write("\nOpção: ");
    }

    private static string? GetSelectedOptions()
    {
        var line = Console.ReadLine();
        if (string.IsNullOrEmpty(line))
        {
            Console.Clear();
            WriteMenuOptions();
            return null;
        }
        
        var componentId = int.Parse(line);
        if (componentId >= Constants.Components.Length)
        {
            Console.WriteLine();
            return null;
        }

        var componentName = Constants.Components[componentId];
        Console.WriteLine();
        
        return componentName;
    }
}