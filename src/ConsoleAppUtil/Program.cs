namespace ConsoleAppUtil;

public class Program
{
    public static void Main(string[] args)
    {
        List<Property> schema1 =
        [
            new("p1", "P1", typeof(string)),
            new("p2", "P2", typeof(int)),
            new("p3", "P3", typeof(bool))
        ];
        
        List<Property> schema2 =
        [
            new("a1", "A1", typeof(string)),
            new("a2", "A2", typeof(string)),
            new("a3", "A3", typeof(DateTime))
        ];
        
        List<Property> schema3 =
        [
            new("p2", "P2", typeof(int)),
            new("p1", "P1", typeof(string)),
            new("p3", "P3", typeof(bool))
        ];

        var type1 = DynamicTypesHelper.CreateType(schema1, "Schema1");
        var type2 = DynamicTypesHelper.CreateType(schema2, "Schema2");

        var _type1 = DynamicTypesHelper.CreateType(schema3, "Schema1New");

        Console.WriteLine();
    }
}