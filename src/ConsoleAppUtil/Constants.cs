namespace ConsoleAppUtil;

public static class Constants
{
    public static string[] Components { get; } =
    [
        ComponentName.InheritanceEfCore,
        ComponentName.Cryptography,
        ComponentName.InMemoryMessageBus,
        ComponentName.TcpServer
    ];
    
    public static class ComponentName
    {
        public const string InheritanceEfCore = nameof(InheritanceEfCore);
        public const string Cryptography = nameof(Cryptography);
        public const string InMemoryMessageBus = nameof(InMemoryMessageBus);
        public const string TcpServer = nameof(TcpServer);
    }
}