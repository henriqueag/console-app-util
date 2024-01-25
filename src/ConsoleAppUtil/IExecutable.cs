namespace ConsoleAppUtil;

public interface IExecutable 
{
    string ComponentName { get; }

    Task ExecuteAsync();
}