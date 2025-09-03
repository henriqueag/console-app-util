using System.Text.Json;
using ConsoleAppUtil.Filter.Database;
using Microsoft.EntityFrameworkCore;

namespace ConsoleAppUtil.Filter;

public class FilterExecutable : IExecutable, IDisposable
{
    public string ComponentName => Constants.ComponentName.Filter;

    private FilterDbContext DbContext { get; } = FilterDbContext.New();
    private ResourceFileWatcher ResourceFileWatcher { get; } = new();
    
    public async Task ExecuteAsync()
    {
        return;
        
        var filter = CreateFilter(new BusinessObject());
        var businessObject = new BusinessObject();
        
        // var filter = Filter.NewAggregation(OperatorType.And);
        
        var validationResult = await new FilterValidator().ValidateAsync(filter);
        //
        // Console.WriteLine(JsonSerializer.Serialize(validationResult.Errors.Select(x => x.ErrorCode)));
        
        // var filter = await Init();
        
        //filter?.Serialize();
        
        Console.WriteLine();
    }
    
    public void Dispose()
    {
        GC.SuppressFinalize(this);
        
        DbContext.Dispose();
        ResourceFileWatcher.Dispose();
    }

    private async Task<Filter?> Init()
    {
        var businessObjectId = Guid.Parse("51a6e72e-8794-4001-8721-16ce4cedb819");
        var businessObject = await DbContext.BusinessObjects.FindAsync(businessObjectId);

        if (businessObject is not null)
        {
            return await GetRootFilter(businessObject);
        }
        
        businessObject = new BusinessObject
        {
            Id = Guid.Parse("51a6e72e-8794-4001-8721-16ce4cedb819"),
            Name = "businessObject"
        };
            
        DbContext.BusinessObjects.Add(businessObject);
        await DbContext.SaveChangesAsync();
            
        var filter = CreateFilter(businessObject);

        DbContext.Filters.Add(filter);
        await DbContext.SaveChangesAsync();

        return filter;
    }
    
    private async Task<Filter?> GetRootFilter(BusinessObject businessObject)
    {
        var filters = await DbContext.Filters
            .Include(x => x.Conditions)
            .Where(x => x.BusinessObjectId == businessObject.Id)
            .ToListAsync();

        return filters.FirstOrDefault(x => x.Parent is null);
    }

    private static Filter CreateFilter(BusinessObject businessObject)
    {
        var filterRequest = CreateFilterRequest();

        var root = filterRequest.ToFilter();

        var order = 1;
        
        root.BusinessObject = businessObject;
        root.Order = order;
        root.Parent = null;
        
        foreach (var condition in filterRequest.Conditions ?? [])
        {
            FillFilterConditions(condition, root, businessObject, ++order);
        }

        return root;
    }

    private static void FillFilterConditions(FilterRequest condition, Filter parent, BusinessObject businessObject, int order)
    {
        var filterCondition = condition.ToFilter();
        
        filterCondition.BusinessObject = businessObject;
        filterCondition.Order = order;
        filterCondition.Parent = parent;

        if (condition is { Operator: OperatorType.Split, Filters: not null })
        {
            condition.Conditions?.Add(condition.Filters);
            condition.Filters = null;
        }
        
        parent.AddCondition(filterCondition);
        
        foreach (var subCondition in condition.Conditions ?? [])
        {
            FillFilterConditions(subCondition, filterCondition, businessObject, ++order);
        }
    }
    
    private static FilterRequest CreateFilterRequest()
    {
        var and = FilterRequest.NewAggregation(OperatorType.And);
        
        and.Conditions?.Add(FilterRequest.NewCondition(OperatorType.Equal, "property1", "value1"));
        and.Conditions?.Add(FilterRequest.NewCondition(OperatorType.Like, "property2", "value2"));
        
        var split1And = FilterRequest.NewAggregation(OperatorType.And);
        var split1 = FilterRequest.NewSplitCondition("nestedProperty1", split1And); 
        
        and.Conditions?.Add(split1);
        
        split1And.Conditions?.Add(FilterRequest.NewCondition(OperatorType.GreaterThan, "property1", 100));
        split1And.Conditions?.Add(FilterRequest.NewCondition(OperatorType.LessOrEquals, "property2", DateTime.Now));
        
        var split2And = FilterRequest.NewAggregation(OperatorType.Or);
        var split2 = FilterRequest.NewSplitCondition("nestedProperty2", split2And); 
        
        split1And.Conditions?.Add(split2);
        
        split2And.Conditions?.Add(FilterRequest.NewCondition(OperatorType.Equal, "childProperty1", true));
        split2And.Conditions?.Add(FilterRequest.NewCondition(OperatorType.LessOrEquals, "childProperty2", 21000));
        
        and.Serialize();
        
        return and;
    }
}