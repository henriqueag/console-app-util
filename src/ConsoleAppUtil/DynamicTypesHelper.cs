using System.ComponentModel;
using System.Reflection;
using System.Reflection.Emit;

namespace ConsoleAppUtil;

public static class DynamicTypesHelper
{
    private static readonly Dictionary<GeneratedTypeKey, Type> s_generatedTypes = new(GeneratedTypeKey.Comparer);

    private static readonly ModuleBuilder s_moduleBuilder = AssemblyBuilder
        .DefineDynamicAssembly(new AssemblyName(GetAssemblyName()), AssemblyBuilderAccess.RunAndCollect)
        .DefineDynamicModule("MainModule");

    public static Type CreateType(IEnumerable<Property> properties, string typeName)
    {
        var propertiesArray = properties as Property[] ?? properties.ToArray();
        
        var key = new GeneratedTypeKey(propertiesArray);
        
        if (s_generatedTypes.TryGetValue(key, out var type))
        {
            return type;
        }
        
        var typeBuilder = s_moduleBuilder.DefineType($"{typeName}_{GetPostfix()}", TypeAttributes.Public | TypeAttributes.AutoClass | TypeAttributes.BeforeFieldInit, null);
        typeBuilder.DefineDefaultConstructor(MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName);

        foreach (var property in propertiesArray)
        {
            var field = typeBuilder.DefineField($"_{property.Name}", property.Type, FieldAttributes.Private);
            
            var propertyBuilder = typeBuilder.DefineProperty(property.Name, PropertyAttributes.HasDefault, property.Type, null);
            
            const MethodAttributes methodAttrs = MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName;
            
            var methodBuilder1 = typeBuilder.DefineMethod($"get_{property.Name}", methodAttrs, property.Type, Type.EmptyTypes);
            var ilGenerator1 = methodBuilder1.GetILGenerator();
            ilGenerator1.Emit(OpCodes.Ldarg_0);
            ilGenerator1.Emit(OpCodes.Ldfld, field);
            ilGenerator1.Emit(OpCodes.Ret);
            
            var methodBuilder2 = typeBuilder.DefineMethod($"set_{property.Name}", methodAttrs, null, [property.Type]);
            var ilGenerator2 = methodBuilder2.GetILGenerator();
            var loc1 = ilGenerator2.DefineLabel();
            var loc2 = ilGenerator2.DefineLabel();
            
            ilGenerator2.MarkLabel(loc1);
            ilGenerator2.Emit(OpCodes.Ldarg_0);
            ilGenerator2.Emit(OpCodes.Ldarg_1);
            ilGenerator2.Emit(OpCodes.Stfld, field);
            ilGenerator2.Emit(OpCodes.Nop);
            ilGenerator2.MarkLabel(loc2);
            ilGenerator2.Emit(OpCodes.Ret);

            if (!string.IsNullOrEmpty(property.DisplayName))
            {
                var ctor = typeof(DisplayNameAttribute).GetConstructor([typeof(string)])!;
                var customAttrBuilder = new CustomAttributeBuilder(ctor, [property.DisplayName]);
                propertyBuilder.SetCustomAttribute(customAttrBuilder);
            }
            
            propertyBuilder.SetGetMethod(methodBuilder1);
            propertyBuilder.SetSetMethod(methodBuilder2);
        }
        
        var createdType = typeBuilder.CreateType();
        s_generatedTypes.TryAdd(key, createdType);
        return createdType;
    }
    
    private static string GetPostfix() => Guid.NewGuid().ToString();

    private static string GetAssemblyName() => GetPostfix();
    
    private readonly struct GeneratedTypeKey : IEquatable<GeneratedTypeKey>
    {
        public static IEqualityComparer<GeneratedTypeKey> Comparer { get; } = new GeneratedTypeKeyEqualityComparer();

        private int Hash { get; }
        private Property[] Properties { get; }

        public GeneratedTypeKey(IEnumerable<Property> properties)
        {
            Properties = properties.ToArray();
            Hash = HashCodeHelper.CalculateGenericList(Properties.OrderBy(x => x.Name).ToList());
        }

        public bool Equals(GeneratedTypeKey other) => Comparer.Equals(this, other);

        public override bool Equals(object? obj) => throw new NotSupportedException();

        public override int GetHashCode() => Hash;

        private class GeneratedTypeKeyEqualityComparer : IEqualityComparer<GeneratedTypeKey>
        {
            public bool Equals(GeneratedTypeKey x, GeneratedTypeKey y)
            {
                return x.Properties.Length == y.Properties.Length 
                       && x.Properties.All(keyProperty => y.Properties.Any(p => p.Equals(keyProperty)));
            }

            public int GetHashCode(GeneratedTypeKey key) => key.Hash;
        }
    }
}