using System.Text.Json.Serialization;

namespace ConsoleAppUtil.Filter;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PropertyFilter
{
    NotSupported = 1,
    Required = 2,
    Optional = 3
}