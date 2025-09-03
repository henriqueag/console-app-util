using System.Text.Json;
using System.Text.Json.Serialization;

namespace ConsoleAppUtil.Filter;

public class Filter
{
    private static readonly JsonSerializerOptions s_serializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true
    };
    
    public Guid Id { get; init; } = Guid.NewGuid();
    public OperatorType Operator { get; init; }
    public int Order { get; set; }
    public string? Property { get; init; }
    public ICollection<object>? Values { get; init; }
    public ICollection<string>? Parameters { get; init; }
    public ICollection<Filter>? Conditions { get; set; }

    public Guid? ParentId { get; set; }
    public virtual Filter? Parent { get; set; }
    
    public Guid BusinessObjectId { get; set; }
    public virtual BusinessObject? BusinessObject { get; set; }

    public static Filter NewAggregation(OperatorType @operator)
    {
        return new Filter
        {
            Operator = @operator, 
            Conditions = []
        };
    }

    public static Filter NewCondition(OperatorType @operator, string property, object value)
    {
        return new Filter
        {
            Operator = @operator,
            Property = property,
            Values = new List<object> { value }
        };
    }

    public static Filter NewSplitCondition(string property, Filter aggregation, BusinessObject businessObject)
    {
        aggregation.BusinessObject = businessObject;
        
        return new Filter
        {
            Operator = OperatorType.Split,
            Property = property,
            Conditions = [aggregation]
        };
    }
    
    public void AddCondition(Filter condition)
    {
        Conditions ??= new List<Filter>();
        Conditions.Add(condition);
        
        condition.Parent = this;
        condition.BusinessObject = BusinessObject;
    }

    public void Serialize()
    {
        Normalize();
        Console.WriteLine(JsonSerializer.Serialize(this, s_serializerOptions));
    }

    private void Normalize()
    {
        if (BusinessObject is not null)
        {
            BusinessObjectId = BusinessObject.Id;
            BusinessObject = null;
        }
        
        if (Parent is not null)
        {
            ParentId = Parent.Id;
            Parent = null;
        }

        foreach (var condition in (Conditions ?? []).OrderBy(x => x.Order))
        {
            condition.Normalize();
        }
    }
}