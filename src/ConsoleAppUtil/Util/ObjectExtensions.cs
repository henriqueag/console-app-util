using System.Text.Encodings.Web;
using System.Text.Json;

namespace ConsoleAppUtil.Util;

public static class ObjectExtensions
{
    private static readonly JsonSerializerOptions s_serializerOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    
    public static string ToJson(this object value)
    {
        return JsonSerializer.Serialize(value, s_serializerOptions);
    }
}