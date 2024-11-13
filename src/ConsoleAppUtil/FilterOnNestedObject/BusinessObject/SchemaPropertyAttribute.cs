using ConsoleAppUtil.FilterOnNestedObject.Models;

namespace ConsoleAppUtil.FilterOnNestedObject.BusinessObject;

[AttributeUsage(AttributeTargets.Property)]
public class SchemaPropertyAttribute(string name, string type) : Attribute
{
    public SchemaPropertyAttribute(string name, string type, Type childType, string joinTable, string leftColumn, string rightColumn)
        : this(name, type)
    {
        ChildType = childType;
        JoinDefinition = new JoinDefinition(joinTable, leftColumn, rightColumn);
    }
    
    public string Name { get; } = name;
    public string Type { get; } = type;
    public Type? ChildType { get; }
    public JoinDefinition? JoinDefinition { get; }
}