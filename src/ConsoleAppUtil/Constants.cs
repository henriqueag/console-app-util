namespace ConsoleAppUtil;

public static class Constants
{
    public static readonly Dictionary<int, string> Components = new()
    {
        { 1, ComponentName.PollyRetry },
        { 2, ComponentName.InheritanceEfCore },
        { 3, ComponentName.BusinessObject }
    };
    
    public static class ComponentName
    {
        public const string PollyRetry = nameof(PollyRetry);
        public const string InheritanceEfCore = nameof(InheritanceEfCore);
        public const string BusinessObject = nameof(BusinessObject);
    }
}