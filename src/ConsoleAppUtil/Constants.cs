namespace ConsoleAppUtil;

public static class Constants
{
    public static readonly Dictionary<int, string> Components = new()
    {
        { 1, ComponentName.Recursion },
        { 2, ComponentName.OrderedFilter }
    };
    
    public static class ComponentName
    {
        public const string Recursion = nameof(Recursion);
        public const string OrderedFilter = nameof(OrderedFilter);
    }
}