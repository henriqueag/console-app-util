using System.Text.Json.Serialization;
using ConsoleAppUtil.FilterOnNestedObject.Models;

namespace ConsoleAppUtil.FilterOnNestedObject.BusinessObject;

public class SchemaProperty
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = null!;

    [JsonPropertyName("displayName")]
    public string DisplayName { get; init; } = null!;

    [JsonPropertyName("type")]
    public string Type { get; init; } = null!;

    [JsonPropertyName("filter")]
    public PropertyFilter Filter { get; init; } = new PropertyFilter();

    [JsonPropertyName("properties")]
    public List<SchemaProperty> Properties { get; init; } = [];
    
    [JsonIgnore]
    public Dictionary<string, JoinDefinition> JoinMap { get; } = new();
}