namespace ConsoleAppUtil.TaskWhenAll;

public class TaskWaitAllExecutable : IExecutable
{
    public string ComponentName => Constants.ComponentName.TaskWaitAll;

    public async Task ExecuteAsync()
    {
        Task[] tasks =
        [
            Task.Run(() => throw new NullReferenceException("Erro de referência nula")),
            Task.Run(() => throw new InvalidOperationException("Erro de operação inválida")),
            Task.Run(() => throw new InvalidCastException("Erro de cast inválido")),
        ];

        try
        {
            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            Console.WriteLine();
        }
    }
}