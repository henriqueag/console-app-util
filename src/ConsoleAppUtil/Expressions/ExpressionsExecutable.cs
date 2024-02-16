using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using Bogus;

namespace ConsoleAppUtil.Expressions;

public class ExpressionsExecutable : IExecutable
{
    public string ComponentName => Constants.ComponentName.Expressions;
    
    public Task ExecuteAsync()
    {
        var employees = EmployeeRepository.Collection;
        
        var filter = new BusinessObjectFilter
        {
            Operator = FilterOperators.And,
            Conditions =
            [
                // new BusinessObjectFilter
                // {
                //     Operator = FilterOperators.In,
                //     Property = "Id",
                //     Values = [1,2,3,4,5]
                // },
                new BusinessObjectFilter
                {
                    Operator = FilterOperators.Like,
                    Property = "Nome",
                    Values = ["Souza"]
                },
                new BusinessObjectFilter
                {
                    Operator = FilterOperators.Or,
                    Conditions = 
                    [
                        new BusinessObjectFilter
                        {
                            Operator = FilterOperators.Between,
                            Property = "DataAdmissao",
                            Values = [new DateTime(2021, 08, 01), new DateTime(2022, 03, 31)]
                        }
                    ]
                }
            ]
        };

        var result = employees.ApplyFilter(filter);
        var resultAsList = result.OrderBy(x => x["DataAdmissao"]).ToList();
        
        return Task.CompletedTask;
    }
}

public class EmployeeRepository
{
    private static readonly Lazy<IEnumerable<IDictionary<string, object?>>> s_lazyData = new(Init);

    public static IEnumerable<IDictionary<string, object?>> Collection => s_lazyData.Value;

    private static List<IDictionary<string, object?>> Init()
    {
        const string filename = @"C:\Temp\console-app-util\src\ConsoleAppUtil\Expressions\employees.json";
        var json = File.ReadAllText(filename);
        var data = JsonSerializer.Deserialize<IEnumerable<Employee>>(json);
        var dataDict = new List<IDictionary<string, object?>>();

        foreach (var item in data ?? Enumerable.Empty<Employee>())
        {
            var props = item.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
            var row = new Dictionary<string, object?>();
            foreach (var prop in props)
            {
                var value = prop.GetValue(item);
                row.Add(prop.Name, value);
            }
            
            dataDict.Add(row);
        }

        return dataDict;
    }
}

public class Employee
{
    
    public int Id { get; set; }
    public string? Nome { get; set; }
    public string? Cargo { get; set; }
    public string? Departamento { get; set; }
    public DateTime DataNasc { get; set; }
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public string? Endereco { get; set; }
    public double Salario { get; set; }
    public DateTime DataAdmissao { get; set; }
}

public class EmployeeFaker
{
    private static readonly Dictionary<string, List<string>> s_departmentsAndRoles = new()
    {
        { "Tecnologia", ["Desenvolvedor", "Analista de Sistemas", "Gerente de TI"] },
        { "Recursos Humanos", ["Recrutador", "Analista de RH", "Gerente de RH"] },
        { "Financeiro", ["Contador", "Analista Financeiro", "Gerente Financeiro"] },
        { "Marketing", ["Assistente de Marketing", "Analista de Marketing", "Gerente de Marketing"] },
        { "Vendas", ["Vendedor", "Consultor de Vendas", "Gerente de Vendas"] }
    };

    public static IEnumerable<IDictionary<string, object?>> GenerateManyEmployees(int count)
    {
        var data = CreateFaker().Generate(count).OrderBy(x => x.Id);
        var dataDict = new List<IDictionary<string, object?>>();

        foreach (var item in data)
        {
            var properties = item.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
            var row = new Dictionary<string, object?>();
            foreach (var prop in properties)
            {
                var value = prop.GetValue(item);
                row.Add(prop.Name, value);
            }
            
            dataDict.Add(row);
        }

        return dataDict;
    }
    
    private static Faker<Employee> CreateFaker()
    {
        return new Faker<Employee>("pt_BR")
            .RuleFor(f => f.Id, f => f.IndexFaker + 1)
            .RuleFor(f => f.Nome, f => f.Person.FullName)
            .RuleFor(f => f.Departamento, f => f.PickRandom<string>(s_departmentsAndRoles.Keys))
            .RuleFor(f => f.Cargo, (f, u) => f.PickRandom(s_departmentsAndRoles[u.Departamento!]))
            .RuleFor(f => f.DataNasc, f => f.Date.Between(new DateTime(1990, 1, 1), new DateTime(2002, 1, 1)))
            .RuleFor(f => f.Email, (f, u) => f.Internet.Email(u.Nome))
            .RuleFor(f => f.Telefone, f => f.Phone.PhoneNumber("(##) 9####-####"))
            .RuleFor(f => f.Endereco, f => f.Address.StreetAddress())
            .RuleFor(f => f.Salario, f => f.Random.Double(1000, 10000))
            .RuleFor(f => f.DataAdmissao, f => f.Date.Between(new DateTime(2019, 1, 1), new DateTime(2023, 11, 10)));
    }
}