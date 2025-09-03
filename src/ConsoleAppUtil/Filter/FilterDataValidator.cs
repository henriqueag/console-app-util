using FluentValidation;
using FluentValidation.Results;

namespace ConsoleAppUtil.Filter;

public class FilterDataValidator : AbstractValidator<Filter>
{
    private readonly Dictionary<string, Property> _schema;
    
    private static readonly Dictionary<OperatorType, string[]> s_propertyTypesMap = CreateOperatorDictionary();
    private static readonly HashSet<OperatorType> s_valueOperators = GetValueOperators();
    
    public FilterDataValidator(Dictionary<string, Property> schema)
    {
        _schema = schema;
        ConfigureRules();
    }

    public override async Task<ValidationResult> ValidateAsync(ValidationContext<Filter> context, CancellationToken cancellationToken = default)
    {
        var result = await base.ValidateAsync(context, cancellationToken);

        var instance = context.InstanceToValidate;

        var index = 0;
        foreach (var condition in instance.Conditions ?? [])
        {
            var childContext = context.CloneForChildValidator(condition);
            childContext.PropertyChain.Add(nameof(Filter.Conditions));
            childContext.PropertyChain.AddIndexer(index);
            var childValidator = new FilterDataValidator(_schema);
            _ = childValidator.ValidateAsync(childContext, cancellationToken);
            index++;
        }

        return result;
    }

    private void ConfigureRules()
    {
        RuleFor(x => x.Operator)
            .Must(x => x != OperatorType.None)
            .WithErrorCode("operator-required-none");

        RuleFor(x => x.Conditions)
            .Must(x => x?.Count > 0)
            .When(x => x.Operator is OperatorType.And or OperatorType.Or)
            .WithErrorCode("minimum-one-condition-for-aggregate-operator");

        When(x => x.Operator == OperatorType.Split, () =>
        {
            RuleFor(x => x.Property)
                .NotEmpty()
                .WithErrorCode("split-operator-required-property");

            When(x => !string.IsNullOrEmpty(x.Property), () =>
            {
                RuleFor(x => x.Conditions)
                    .Must(BeAggregateCondition)
                    .WithErrorCode("maximum-one-aggregate-condition-for-split-operator");
            });
        });

        When(x => s_valueOperators.Contains(x.Operator), () =>
        {
            RuleFor(x => x.Property)
                .NotEmpty()
                .WithErrorCode("value-condition-require-property");

            When(x => !string.IsNullOrEmpty(x.Property), () =>
            {
                RuleFor(x => x.Property)
                    .MaximumLength(128)
                    .WithErrorCode("value-condition-property-exceeds-maximum-size");

                RuleFor(x => x)
                    .Must(HaveParametersOrValues)
                    .When(x => x.Operator is not OperatorType.IsNull and not OperatorType.IsNotNull and not OperatorType.Split)
                    .WithName(x => x.Property)
                    .WithErrorCode("value-condition-require-parameters-or-values");

                RuleFor(x => x)
                    .Must(BeFilterableProperty)
                    .When(x => _schema.ContainsKey(x.Property!))
                    .WithName(x => x.Property)
                    .WithErrorCode("value-condition-property-not-filterable");

                RuleFor(x => x)
                    .Must(HaveCompatibleOperatorForPropertyType)
                    .WithName(x => x.Property)
                    .WithErrorCode("value-condition-operator-should-respect-field-type");
            });

        });
    }
    
    private static bool BeAggregateCondition(ICollection<Filter>? conditions)
    {
        conditions ??= new List<Filter>();
        
        return conditions.Count == 1 
               && conditions.First().Operator is OperatorType.And or OperatorType.Or;
    }
    
    private static bool HaveParametersOrValues(Filter filter)
    {
        var hasParameters = filter.Parameters?.Count > 0;
        var hasValues = filter.Values?.Count > 0;
        return hasParameters != hasValues;
    }

    private bool BeFilterableProperty(Filter filter)
    {
        return _schema.TryGetValue(filter.Property!, out var propertySchema)
               && propertySchema.Filters != PropertyFilter.NotSupported;
    }
    
    private bool HaveCompatibleOperatorForPropertyType(Filter filter)
    {
        if (!_schema.TryGetValue(filter.Property!, out var propertySchema))
        {
            return false;
        }
        
        s_propertyTypesMap.TryGetValue(filter.Operator, out var propertyTypes);
        var result = propertyTypes?.Contains(propertySchema.Type) == true;
        return result;
    }
    
    private static HashSet<OperatorType> GetValueOperators()
    {
        return s_propertyTypesMap.Where(x => x.Value.Length > 0)
            .Select(x => x.Key)
            .ToHashSet();
    }
    
    private static Dictionary<OperatorType, string[]> CreateOperatorDictionary()
    {
        return new Dictionary<OperatorType, string[]>
        {
            { OperatorType.None, [] },
            { OperatorType.And, [] },
            { OperatorType.Or, [] },
            { OperatorType.Split, ["array"] },
            { OperatorType.In, ["string", "number", "date", "boolean"] },
            { OperatorType.NotIn, ["string", "number", "date", "boolean"] },
            { OperatorType.Between, ["number", "date"] },
            { OperatorType.LessThan, ["string", "number", "date"] },
            { OperatorType.GreaterThan, ["string", "number", "date"] },
            { OperatorType.LessOrEquals, ["string", "number", "date"] },
            { OperatorType.GreaterOrEquals, ["string", "number", "date"] },
            { OperatorType.Equal, ["string", "number", "date", "boolean"] },
            { OperatorType.NotEqual, ["string", "number", "date", "boolean"] },
            { OperatorType.IsNull, ["string", "number", "date", "boolean"] },
            { OperatorType.IsNotNull, ["string", "number", "date", "boolean"] },
            { OperatorType.Like, ["string"] },
            { OperatorType.NotLike, ["string"] }
        };
    }
}