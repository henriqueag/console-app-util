using System.Text.Json;
using System.Text.Json.Serialization;
using ConsoleAppUtil.Util;

namespace ConsoleAppUtil.FilterOnNestedObject.Models;

public class FilterCondition
{
    public OperatorType? Operator { get; init; }
    public string? Property { get; init; }
    public IEnumerable<object> Values { get; init; } = [];
    public IEnumerable<FilterCondition> Conditions { get; init; } = [];
    
    public object GetFirstValue() => Values.First();
    public object GetLastValue() => Values.Last();

    public static FilterCondition Deserialize(string json)
        => JsonSerializer.Deserialize<FilterCondition>(json, options: JsonSerializerOptionsDefault.Default)!;
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum OperatorType
{
    Or,
    And,
    
    Split,

    In,
    NotIn,
    Between,
    LessThan,
    GreaterThan,
    LessOrEquals,
    GreaterOrEquals,
    Equal,
    NotEqual,
    IsNull,
    IsNotNull,
    Like,
    NotLike
}