using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleAppUtil.Recursion;

public record Property(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("displayName")] string DisplayName,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("properties")] ICollection<Property> Properties)
{
    [JsonPropertyName("parentId")]
    public Guid? ParentId { get; set; }
}

public class RecursionExecutable : IExecutable
{
    public string ComponentName => Constants.ComponentName.Recursion;

    public Task ExecuteAsync()
    {
        // var data = GetData();
        // var properties = new List<Property>();
        //
        // FillProperties(data, null, properties);
        //
        // Console.WriteLine(properties.ToJson());

        var json = $$"""
        {
            "nome": "Desenvolvimento",
            "gerente": null,
            "funcionarios": [
                {
                    "nome": "Ana Martins",
                    "cargo": "Desenvolvedor Sênior",
                    "email": null
                },
                {
                    "nome": "Carlos Rocha",
                    "cargo": "Desenvolvedor Júnior",
                    "email": "carlos.rocha@techsolutions.com"
                }
            ]
        }
        """;

        var data = JsonSerializer.Deserialize<IDictionary<string, object>>(json)!;
        var properties = new List<Property>();
        
        FillProperties(data, null, properties);
        
        Console.WriteLine(properties.ToJson());
        
        return Task.CompletedTask;
    }

    private static void FillProperties(IDictionary<string, object>? data, Property? parent, ICollection<Property> properties)
    {
        foreach (var item in data ?? new Dictionary<string, object>())
        {
            var type = GetStrongTyping(item.Value);
            var property = new Property(Guid.NewGuid(), item.Key, item.Key, GetTypeName(type.GetType()), []);

            if (parent is not null)
            {
                property.ParentId = parent.Id;
            }
            
            properties.Add(property);

            if (type is not JsonElement { ValueKind: JsonValueKind.Array } jsonElement)
            {
                continue;
            }
            
            var objects = jsonElement.Deserialize<IEnumerable<IDictionary<string, object>>>();
            var head = objects?.FirstOrDefault() ?? new Dictionary<string, object>();
                
            FillProperties(head, property, property.Properties);
        }
    }
    
    private static object GetStrongTyping(object value)
    {
        if (value is not JsonElement jsonElement)
        {
            return string.Empty;
        }

        object stronglyTypedValue = jsonElement.ValueKind switch
        {
            JsonValueKind.Number => jsonElement.GetDouble(),
            JsonValueKind.True or JsonValueKind.False => jsonElement.GetBoolean(),
            JsonValueKind.String => jsonElement.TryGetDateTime(out var dateTime) 
                ? dateTime 
                : jsonElement.GetString() ?? string.Empty,
            JsonValueKind.Array => jsonElement,
            _ => string.Empty
        };

        return stronglyTypedValue;
    }

    private static string GetTypeName(MemberInfo type)
    {
        return type.Name == nameof(JsonElement) ? "Array" : type.Name;
    }

    private static IDictionary<string, object> GetData()
    {
        const string json = """
        {
            "nome": "Tech Solutions",
            "endereco": "1234, Tech Park, Silicon Valley",
            "departamentos": [
                {
                    "nome": "Desenvolvimento",
                    "gerente": "João Silva",
                    "funcionarios": [
                        {
                            "nome": "Ana Martins",
                            "cargo": "Desenvolvedor Sênior",
                            "email": "ana.martins@techsolutions.com"
                        },
                        {
                            "nome": "Carlos Rocha",
                            "cargo": "Desenvolvedor Júnior",
                            "email": "carlos.rocha@techsolutions.com"
                        }
                    ]
                },
                {
                    "nome": "Vendas",
                    "gerente": "Mariana Costa",
                    "funcionarios": [
                        {
                            "nome": "Ricardo Dias",
                            "cargo": "Representante de Vendas",
                            "email": "ricardo.dias@techsolutions.com"
                        },
                        {
                            "nome": "Luisa Neves",
                            "cargo": "Especialista em Vendas",
                            "email": "luisa.neves@techsolutions.com"
                        }
                    ]
                }
            ]
        }
        """;

        return JsonSerializer.Deserialize<IDictionary<string, object>>(json)!;
    }
}