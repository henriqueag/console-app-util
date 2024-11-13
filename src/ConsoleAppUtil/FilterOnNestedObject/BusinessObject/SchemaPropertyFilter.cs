using System.Text.Json.Serialization;

namespace ConsoleAppUtil.FilterOnNestedObject.BusinessObject;

public class PropertyFilter
{
    [JsonPropertyName("isRequired")]
    public bool IsRequired { get; init; }
    
    [JsonPropertyName("lookupUrl"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string LookupUrl { get; init; } = null!;

    [JsonPropertyName("optionsUrl"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string OptionsUrl { get; init; } = null!;
}