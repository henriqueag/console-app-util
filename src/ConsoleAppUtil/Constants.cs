namespace ConsoleAppUtil;

public static class Constants
{
    public static string[] Components { get; } =
    [
        ComponentName.Exit,
        ComponentName.FilterOnNestedObject,
    ];
    
    public static class ComponentName
    {
        public const string Exit = nameof(Exit);
        public const string FilterOnNestedObject = nameof(FilterOnNestedObject);
    }
}