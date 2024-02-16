namespace ConsoleAppUtil.Expressions;

public class BusinessObjectFilter
{
    public string? Property { get; set; }
    public string Operator { get; set; } = null!;
    public IEnumerable<object?> Values { get; set; } = [];
    public IEnumerable<BusinessObjectFilter> Conditions { get; set; } = [];
}