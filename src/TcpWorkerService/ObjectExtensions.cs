using System.Text.Encodings.Web;
using System.Text.Json;

namespace TcpWorkerService;

public static class ObjectExtensions
{
    private static readonly JsonSerializerOptions s_serializerOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    
    public static string ToJson(this object value)
    {
        return JsonSerializer.Serialize(value, s_serializerOptions);
    }

    public static byte[] ToUtf8Bytes(this object value)
    {
        return JsonSerializer.SerializeToUtf8Bytes(value);
    }

    public static T? FromJson<T>(this string json)
    {
        return JsonSerializer.Deserialize<T>(json, s_serializerOptions);
    }
}