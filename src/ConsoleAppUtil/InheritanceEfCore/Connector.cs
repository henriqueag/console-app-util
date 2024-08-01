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

public class NativeConnector : Connector
{
    public const string ConnectorType = "Native";

    public override string Type { get; protected set; } = ConnectorType;
    public required Uri Uri { get; set; }
}

public class JsonConnector : Connector
{
    public const string ConnectorType = "Json";
    
    public override string Type { get; protected set; } = ConnectorType;
    public required IReadOnlyDictionary<string, object> Data { get; set; }
}