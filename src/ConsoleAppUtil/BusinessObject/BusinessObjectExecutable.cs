using System.Text.Json;
using Bogus;
using Bogus.DataSets;

namespace ConsoleAppUtil.BusinessObject;

public class BusinessObjectExecutable : IExecutable
{
    private static JsonSerializerOptions SerializerOptions { get; } = new()
    {
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true
    };

    private string[] Occupations { get; } = ["Vendedor", "Gerente", "Desenvolvedor", "Analista"];
    private string[] Reasons { get; } = ["Promoção", "Ajuste Anual", "Reajuste", "Mudança de Cargo", "Reconhecimento", "Outros"];
    private Randomizer Randomizer { get; } = new();
    private Faker Faker { get; } = new();

    public string ComponentName => Constants.ComponentName.BusinessObject;

    public Task ExecuteAsync()
    {
        var employees = Enumerable.Range(0, 100).Select(_ => GenerateEmployee()).ToList();

        var lines = new List<object>();
        foreach (var employee in employees)
        {
            var salaryHistory = (employee["salaryHistory"] as List<Dictionary<string, object>>)!;
            foreach (var salary in salaryHistory)
            {
                var line = new Dictionary<string, object>(employee)
                {
                    ["salaryHistory_employeeId"] = salary["employeeId"],
                    ["salaryHistory_changedIn"] = salary["changedIn"],
                    ["salaryHistory_salary"] = salary["salary"],
                    ["salaryHistory_reason"] = salary["reason"]
                };

                line.Remove("salaryHistory");
                lines.Add(line);
            }
        }

        var businessObject = new
        {
            schemaResponse = CreateGetSchemaResponse(),
            dataResponse = CreateGetDataResponse(lines)
        };

        var json = JsonSerializer.Serialize(businessObject, SerializerOptions);
        File.WriteAllText(@"C:\Temp\console-app-util\src\ConsoleAppUtil\BusinessObject\evolucao-salarial.json", json);
        return Task.CompletedTask;
    }

    private static object CreateGetDataResponse(IEnumerable<object> data)
    {
        return new { data, nextPageUrl = string.Empty };
    }

    private static object CreateGetSchemaResponse()
    {
        var schema = new
        {
            name = "evolucao.salarial",
            displayName = "Evolução Salarial",
            description = "Evolução Salarial",
            areas = new string[] { "Criação de gráficos" },
            schemaUrl = "",
            dataUrl = "",
            properties = new object[]
            {
                CreateSchemaProperty("id", "Id Funcionário", "string"),
                CreateSchemaProperty("name", "Nome Funcionário", "string"),
                CreateSchemaProperty("admittedIn", "Admitido Em", "date"),
                CreateSchemaProperty("salary", "Salário", "number"),
                CreateSchemaProperty("occupation", "Ocupação", "string"),
                CreateSchemaProperty("salaryHistory_employeeId", "SH - Id Funcionário", "string"),
                CreateSchemaProperty("salaryHistory_changedIn", "Salário Atualizado Em", "date"),
                CreateSchemaProperty("salaryHistory_salary", "Evolução/Regressão Salário", "number"),
                CreateSchemaProperty("salaryHistory_reason", "Motivo", "string")
            }
        };
        return schema;
    }

    private static object CreateSchemaProperty(string name, string displayName, string type)
    {
        var property = new
        {
            name,
            displayName,
            description = displayName,
            type,
            properties = Array.Empty<object>(),
            filter = new
            {
                isRequired = false
            }
        };
        return property;
    }


    private Dictionary<string, object> GenerateEmployee()
    {
        var admittedIn = Faker.Date.Between(DateTime.Parse("2015-01-01"), DateTime.Now);
        var salary = Math.Round(Randomizer.Double(min: 25000, max: 10000), 2);
        var employeeId = Guid.NewGuid();

        return new Dictionary<string, object>
        {
            { "id", employeeId },
            { "name", Faker.Person.FullName },
            { "admittedIn", admittedIn  },
            { "salary", salary },
            { "occupation", Faker.PickRandom(Occupations) },
            { "salaryHistory", GenerateSalaryHistory(admittedIn, employeeId) }
        };
    }

    private List<Dictionary<string, object>> GenerateSalaryHistory(DateTime admittedIn, Guid employeeId)
    {
        var numberOfChanges = Randomizer.Int(2, 6);
        var lastChangeDate = admittedIn;

        var salaryHistory = Enumerable.Range(0, numberOfChanges)
            .Select(_ =>
            {
                var changeDate = Faker.Date.Between(lastChangeDate, DateTime.Now);
                var item = new Dictionary<string, object>
                {
                    { "employeeId", employeeId },
                    { "changedIn", changeDate.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") },
                    { "salary", Math.Round(Randomizer.Double(min: 25000, max: 10000), 2) },
                    { "reason", Faker.PickRandom(Reasons) }
                };
                lastChangeDate = changeDate;
                return item;
            })
            .OrderBy(x => DateTime.Parse(x["changedIn"].ToString()!))
            .ToList();

        return salaryHistory;
    }
}
/*
function generateEmployee() {
    const admittedIn = faker.date.between({ from: '2015-01-01', to: '2024-12-31' }).toISOString();
    const salary = faker.finance.amount({ min: 30000, max: 100000, dec: 2 });
    const id = uuidv4()
    
    return {
        id: id,
        name: faker.person.fullName(),
        admittedIn: admittedIn,
        salary: salary,
        occupation: faker.helpers.arrayElement(occupations),
        salaryHistory: generateSalaryHistory(admittedIn, id)
    };
}

export default function generateEmployees(numberOfEmployees = 100) {
    var data = Array.from({ length: numberOfEmployees }, generateEmployee)
    return data
}
*/