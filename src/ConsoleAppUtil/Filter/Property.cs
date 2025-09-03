using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleAppUtil.Filter;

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