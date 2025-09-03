using System.Text.Json.Serialization;

namespace ConsoleAppUtil.Filter;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum OperatorType
{
    None,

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