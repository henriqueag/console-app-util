using System.Text.Json;

namespace ConsoleAppUtil.Util;

public static class JsonSerializerOptionsDefault
{
    public static readonly JsonSerializerOptions Default = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new ObjectToInferredTypesConverter() }
    };
}