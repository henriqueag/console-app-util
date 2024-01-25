using System.Text.Json.Serialization;
using Mapster;

namespace ConsoleAppUtil.OrderedFilter;

public class FilterResponse
{
    [JsonPropertyName("operator")]
    public string Operator { get; init; } = null!;
    
    [JsonPropertyName("property")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Property { get; init; }
    
    [JsonPropertyName("parameters")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IEnumerable<string>? Parameters { get; init; }
    
    [JsonPropertyName("order")]
    public int Order { get; init; }
    
    [JsonPropertyName("conditions")]
    public List<FilterResponse> Conditions { get; init; } = [];

    public static FilterResponse Parse(Filter filter)
    {
        return new FilterResponse
        {
            Operator = filter.Operator,
            Property = filter.Property,
            Parameters = filter.Parameters,
            Order = filter.Order,
            Conditions = filter.Conditions
                .OrderBy(GetOrderForSorting)
                .ThenBy(f => f.Order)
                .Select(Parse)
                .ToList()
        };
    }

    private static int GetOrderForSorting(Filter filter) 
        => (filter.Operator is "And" or "Or") ? int.MaxValue : filter.Order;
}

public class Filter
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Operator { get; init; } = null!;
    public string? Property { get; init; }
    public IEnumerable<string>? Parameters { get; init; }
    public int Order { get; init; }
    
    public Guid? ParentId { get; init; }
    public Filter Parent { get; init; }
    
    public List<Filter> Conditions { get; init; } = [];
    
    public Guid BusinessObjectId { get; set; }
    public BusinessObject BusinessObject { get; set; }

    public static Filter CreateRoot(string aggOperator, Guid? parentId, Guid businessObjectId, int order)
    {
        return new Filter
        {
            Operator = aggOperator,
            ParentId = parentId, 
            BusinessObjectId = businessObjectId,
            Order = order
        };
    }

    public static Filter CreateCondition(string conditionOperator, string property, IEnumerable<string> parameters, Guid parentId, Guid businessObjectId, int order)
    {
        return new Filter
        {
            Operator = conditionOperator,
            Property = property,
            Parameters = parameters,
            ParentId = parentId,
            BusinessObjectId = businessObjectId,
            Order = order
        };
    }
}