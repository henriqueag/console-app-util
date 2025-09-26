namespace ConsoleAppUtil;

public static class Constants
{
    public static string[] Components { get; } = 
    [
        ComponentName.Exit,
        ComponentName.Filter,
        ComponentName.PropertyFinder,
    ];
    
    public static class ComponentName
    {
        public const string Exit = "Exit";
        public const string Filter = "Filter";
        public const string PropertyFinder = "PropertyFinder";
    }
}