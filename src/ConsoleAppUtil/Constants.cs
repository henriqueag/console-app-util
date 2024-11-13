namespace ConsoleAppUtil;

public static class Constants
{
    public static string[] Components { get; } =
    [
        ComponentName.FilterOnNestedObject,
    ];
    
    public static class ComponentName
    {
        public const string FilterOnNestedObject = nameof(FilterOnNestedObject);
    }
}