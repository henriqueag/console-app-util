using System.Text.Json.Serialization;

namespace ConsoleAppUtil.Filter;

public record Schema
{
    [JsonPropertyName("properties")]
    public IEnumerable<Property> Properties { get; set; } = [];
    
    [JsonPropertyName("parameters")]
    public IEnumerable<Parameter> Parameters { get; set; } = [];
}

public record Property
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;
    
    [JsonPropertyName("type")]
    public string Type { get; set; } = null!;
    
    [JsonPropertyName("filters")]
    public PropertyFilter Filters { get; set; } = PropertyFilter.NotSupported;
    
    [JsonPropertyName("properties")]
    public IEnumerable<Property> Properties { get; set; } = [];
}

public record Parameter
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;
    
    [JsonPropertyName("type")]
    public string Type { get; set; } = null!;
}