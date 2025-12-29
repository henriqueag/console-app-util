namespace ConsoleAppUtil;

public class Property(string name, string displayName, Type type)
{
    public Type Type { get; } = type;
    public string Name { get; } = name;
    public string DisplayName { get; } = displayName;

    public override int GetHashCode()
    {
        return HashCodeHelper.CalculateGeneric(Type.FullName ?? "null", Name, DisplayName);
    }

    public override bool Equals(object? obj)
    {
        return obj is Property property
               && property.Type.FullName == Type.FullName
               && property.Name == Name
               && property.DisplayName == DisplayName;
    }
}