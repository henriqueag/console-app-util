using System.Reflection;
using ConsoleAppUtil.FilterOnNestedObject.Models;

namespace ConsoleAppUtil.FilterOnNestedObject.BusinessObject;

public static class SchemaPropertyHelper
{
    public static IEnumerable<SchemaProperty> BuildSchema(Type type)
    {
        foreach (var propertyInfo in type.GetProperties())
        {
            var attr = propertyInfo.GetCustomAttribute<SchemaPropertyAttribute>();
            if (attr is null) continue;
        
            if (attr.Type == "array")
            {
                var arrayProperty = new SchemaProperty
                {
                    Name = attr.Name,
                    DisplayName = attr.Name,
                    Type = attr.Type
                };
                
                arrayProperty.JoinMap.Add(attr.Name, attr.JoinDefinition!);
                
                yield return arrayProperty;
                
                foreach (var childProperty in BuildSchema(attr.ChildType!))
                {
                    arrayProperty.Properties.Add(childProperty);
                }
            }
            else
            {
                yield return new SchemaProperty
                {
                    Name = attr.Name,
                    DisplayName = attr.Name,
                    Type = attr.Type
                };
            }
        }
    }

    public static Dictionary<string, JoinDefinition> FlattenJoinDefinitionMap(IEnumerable<SchemaProperty> properties)
    {
        var joinMap = new Dictionary<string, JoinDefinition>();
        FlattenJoinDefinitionMap(properties, joinMap);
        return joinMap;
    }
    
    private static void FlattenJoinDefinitionMap(IEnumerable<SchemaProperty> properties, IDictionary<string, JoinDefinition> joinMap)
    {
        foreach (var property in properties)
        {
            if (property.JoinMap.Count <= 0) continue;
            
            foreach (var (key, value) in property.JoinMap)
            {
                joinMap.TryAdd(key, value);
            }
            
            FlattenJoinDefinitionMap(property.Properties, joinMap);
        }
    }
}