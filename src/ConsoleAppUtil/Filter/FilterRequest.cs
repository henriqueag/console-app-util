using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleAppUtil.Filter;

public class FilterRequest
{
    private static readonly JsonSerializerOptions s_serializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true
    };
    
    [JsonPropertyName("operator")]
    public OperatorType Operator { get; init; }
    
    [JsonPropertyName("property")]
    public string? Property { get; init; }
    
    [JsonPropertyName("values")]
    public ICollection<object>? Values { get; init; }
    
    [JsonPropertyName("parameters")]
    public ICollection<string>? Parameters { get; init; }
    
    [JsonPropertyName("conditions")]
    public ICollection<FilterRequest>? Conditions { get; init; }
    
    [JsonPropertyName("filters")]
    public FilterRequest? Filters { get; set; }

    public static FilterRequest NewAggregation(OperatorType operatorType)
    {
        return new FilterRequest
        {
            Operator = operatorType,
            Conditions = []
        };
    }

    public static FilterRequest NewCondition(OperatorType operatorType, string property, object value)
    {
        return new FilterRequest
        {
            Operator = operatorType,
            Property = property,
            Values = new List<object> { value }
        };
    }

    public static FilterRequest NewSplitCondition(string property, FilterRequest aggregation)
    {
        return new FilterRequest
        {
            Operator = OperatorType.Split,
            Property = property,
            Filters = aggregation
        };
    }

    public void Serialize()
    {
        Console.WriteLine(JsonSerializer.Serialize(this, s_serializerOptions));
    }

    public Filter ToFilter()
    {
        return new Filter
        {
            Operator = Operator,
            Property = Property,
            Values = Values ?? [],
            Parameters = Parameters ?? [],
            Conditions = new List<Filter>()
        };
    }
}