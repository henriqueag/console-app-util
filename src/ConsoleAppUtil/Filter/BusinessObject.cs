namespace ConsoleAppUtil.Filter;

public class BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = null!;
}