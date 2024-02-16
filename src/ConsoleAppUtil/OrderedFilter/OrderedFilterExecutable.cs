using System.Text.Json;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ConsoleAppUtil.OrderedFilter;

public class OrderedFilterExecutable : IExecutable
{
    private readonly BusinessObject _businessObject = new() { Id = Guid.Parse("9aef4b4e-a15c-4e4d-9261-5b2f499d5697") };
    private readonly OrderedFilterDbContext _dbContext;
    
    public OrderedFilterExecutable()
    {
        _dbContext = new OrderedFilterDbContext();
        if (!_dbContext.Database.CanConnect())
        {
            _dbContext.Database.EnsureCreated();
        }
        
        if (_dbContext.BusinessObjects.Any(x => x.Id == _businessObject.Id))
        {
            return;
        }
        
        _dbContext.Add(_businessObject);
        _dbContext.SaveChanges();
    }
    
    public string ComponentName => Constants.ComponentName.OrderedFilter;
    
    public async Task ExecuteAsync()
    {
        const string path = "C:\\Temp\\console-app-util\\src\\ConsoleAppUtil\\OrderedFilter\\filtro-exemplo.json";
        var json = await File.ReadAllTextAsync(path);
        var filterData = JsonSerializer.Deserialize<FilterResponse>(json)!;

        var filter = BuildFilterRecursively(filterData, null, _businessObject.Id, 1);

        Console.WriteLine(filter.ToJson());
        
        // await _dbContext.Database.ExecuteSqlRawAsync("DELETE FROM Filters");
        //
        // _dbContext.Add(GetRootFilter(_businessObject));
        // await _dbContext.SaveChangesAsync();
        //
        // var rootFilter = await _dbContext.Filters
        //     .Where(x => x.BusinessObjectId == _businessObject.Id)
        //     .Include(x => x.Conditions)
        //     .FirstOrDefaultAsync(x => x.ParentId == null)
        //     ;
        //
        // Console.WriteLine($"1 - Recursivamente\n2 - Mapster");
        // Console.Write("Opção: ");
        // var opcao = int.Parse(Console.ReadLine());
        //
        // switch (opcao)
        // {
        //     case 1:
        //     {
        //         var recursive = FilterResponse.Parse(rootFilter!).ToJson();
        //         await File.WriteAllTextAsync("C:\\Temp\\console-app-util\\src\\ConsoleAppUtil\\OrderedFilter\\filtro-exemplo-test.json", recursive);
        //     
        //         Console.WriteLine("Arquivo escrito sem o uso da lib mapster\n");
        //         break;
        //     }
        //     case 2:
        //     {
        //         var mapster = rootFilter.Adapt<FilterResponse>().ToJson();
        //         await File.WriteAllTextAsync("C:\\Temp\\console-app-util\\src\\ConsoleAppUtil\\OrderedFilter\\filtro-exemplo-test.json", mapster);
        //     
        //         Console.WriteLine("Arquivo escrito com o uso da lib mapster\n");
        //         break;
        //     }
        // }
    }

    private static Filter BuildFilterRecursively(FilterResponse filterData, Guid? parentId, Guid businessObjectId, int order)
    {
        var filter = new Filter
        {
            Operator = filterData.Operator,
            Property = filterData.Property,
            Parameters = filterData.Parameters,
            Order = order,
            ParentId = parentId,
            BusinessObjectId = businessObjectId
        };

        var childOrder = 1;
        filter.Conditions = filterData.Conditions
            .Select(node => BuildFilterRecursively(node, filter.Id, businessObjectId, order + childOrder++))
            .ToList();

        return filter;
    }
    
    private static Filter GetRootFilter(BusinessObject businessObject)
    {
        var root = Filter.CreateRoot("And", null, businessObject.Id, 1);
        var conditionA1 = Filter.CreateCondition("Equal", "id", ["id"], root.Id, businessObject.Id, 4);
        var conditionA2 = Filter.CreateCondition("Equal", "cargo", ["cargo"], root.Id, businessObject.Id, 9);
        var conditionA3 = Filter.CreateCondition("Equal", "departamento", ["departamento"], root.Id, businessObject.Id, 2);
        var conditionA4 = Filter.CreateRoot("And", root.Id, businessObject.Id, 8);
        
        root.Conditions.AddRange([conditionA1, conditionA2, conditionA3, conditionA4]);
        
        var conditionB1 = Filter.CreateCondition("Equal", "telefone", ["telefone"], conditionA4.Id, businessObject.Id, 3);
        var conditionB2 = Filter.CreateCondition("Equal", "nome", ["nome"], conditionA4.Id, businessObject.Id, 7);
        var conditionB3 = Filter.CreateRoot("Or", conditionA4.Id, businessObject.Id, 5);

        conditionA4.Conditions.AddRange([conditionB1, conditionB2, conditionB3]);
        
        var conditionC1 = Filter.CreateCondition("Equal", "salario", ["salario"], conditionB3.Id, businessObject.Id, 6);
        var conditionC2 = Filter.CreateCondition("Equal", "data_admissao", ["data_admissao"], conditionB3.Id, businessObject.Id, 11);
        var conditionC3 = Filter.CreateCondition("Equal", "data_nasc", ["data_nasc"], conditionB3.Id, businessObject.Id, 10);

        conditionB3.Conditions.AddRange([conditionC1, conditionC2, conditionC3]);
        
        return root;
    }
}