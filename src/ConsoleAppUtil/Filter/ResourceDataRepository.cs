namespace ConsoleAppUtil.Filter;

public static class ResourceDataRepository
{
    public static IEnumerable<Property> Properties { get; set; } = null!;
    public static FilterRequest Filter { get; set; } = null!;
}