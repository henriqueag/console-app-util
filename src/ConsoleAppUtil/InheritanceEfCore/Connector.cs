namespace ConsoleAppUtil.InheritanceEfCore;

public class Connector
{
    public required int Id { get; set; }
    public required string DisplayName { get; set; }
    public virtual string Type { get; protected set; } = null!;

    public override string ToString()
    {
        return $"Type: {Type}, Display Name: {DisplayName}";
    }
}