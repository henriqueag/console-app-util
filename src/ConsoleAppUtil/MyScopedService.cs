namespace ConsoleAppUtil;

public class MyScopedService
{
    public string Key { get; } = $"{nameof(MyScopedService)}-{Guid.NewGuid()}";
}
