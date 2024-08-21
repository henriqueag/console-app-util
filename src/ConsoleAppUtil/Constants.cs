namespace ConsoleAppUtil;

public static class Constants
{
    public static string[] Components { get; } =
    [
        ComponentName.InheritanceEfCore,
        ComponentName.Cryptography
    ];
    
    public static class ComponentName
    {
        public const string InheritanceEfCore = nameof(InheritanceEfCore);
        public const string Cryptography = nameof(Cryptography);
    }
}