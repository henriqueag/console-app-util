using FluentValidation;
using FluentValidation.Results;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace ConsoleAppUtil.Filter;

public class FilterValidator : AbstractValidator<Filter>
{
    private readonly Dictionary<string, Property> _schema = new();
    
    public FilterValidator()
    {
        FlattenSchema(ResourceDataRepository.Schema.Properties);
        ConfigureRules();
    }

    public override async Task<ValidationResult> ValidateAsync(ValidationContext<Filter> context, CancellationToken cancellation = default)
    {
        var filter = NormalizeFilterPaths(context.InstanceToValidate);
        var copyContext = context.CloneForChildValidator(filter);
        
        await base.ValidateAsync(copyContext, cancellation);
        
        var filterValidator = new FilterDataValidator(_schema);
        var dataValidationResult = await filterValidator.ValidateAsync(copyContext, cancellation);

        var comparer = EqualityComparer<ValidationFailure>.Create(
            equals: (a, b) => a?.ErrorCode == b?.ErrorCode,
            getHashCode: failure => failure.ErrorCode?.GetHashCode() ?? 0
        );
        
        dataValidationResult.Errors = dataValidationResult.Errors.Distinct(comparer).ToList();
        
        return dataValidationResult;
    }

    private void ConfigureRules()
    {
        When(x => x.Parent == null, () =>
        {
            RuleFor(x => x.Operator)
                .Must(x => x is OperatorType.And or OperatorType.Or)
                .WithErrorCode("first-condition-should-be-aggregate-operator");
        });
        
        RuleFor(x => x)
            .Must(HaveAllRequiredProperties)
            .WithErrorCode("all-required-filters-required");
        
        RuleFor(x => x)
            .Must(HaveUniqueParameters)
            .WithErrorCode("duplicate-parameters-not-allowed");
        
        RuleFor(x => x)
            .Must(HaveUniqueParametersFromBusinessObject)
            .WithErrorCode("duplicate-parameters-business-object-not-allowed");
    }

    private bool HaveAllRequiredProperties(Filter filter)
    {
        var requiredProperties = _schema.Where(x => x.Value.Filters == PropertyFilter.Required).Select(x => x.Key);
        var usedProperties = GetUsedProperties(filter);
        var missingProperties = requiredProperties.Where(rp => usedProperties.All(ip => ip != rp));
        return !missingProperties.Any();
    }
    
    private static bool HaveUniqueParameters(Filter filter)
    {
        var parameters = GetAllParameters(filter).ToList();
        return parameters.Distinct().Count() == parameters.Count;
    }
    
    private static bool HaveUniqueParametersFromBusinessObject(Filter filter)
    {
        var filterParameters = GetAllParameters(filter);
        var businessObjectParameters = ResourceDataRepository.Schema.Parameters.Select(x => x.Name);
        var hasDuplicated = filterParameters.Any(fp => businessObjectParameters.Contains(fp));
        return !hasDuplicated;
    }
    
    private static IEnumerable<string> GetAllParameters(Filter filter)
    {
        foreach (var parameter in filter.Parameters ?? [])
        {
            yield return parameter;
        }
            
        foreach (var condition in filter.Conditions ?? [])
        {
            foreach (var parameter in GetAllParameters(condition))
            {
                yield return parameter;
            }
        }
    }
    
    private List<string> GetUsedProperties(Filter filter)
    {
        return GetAllUsedProperties(filter, _schema).Select(x => x.Name).ToList();

        static IEnumerable<Property> GetAllUsedProperties(Filter filter, Dictionary<string, Property> schema)
        {
            if (!string.IsNullOrEmpty(filter.Property) && schema.TryGetValue(filter.Property!, out _))
            {
                yield return new Property { Name = filter.Property! };
            }
            
            foreach (var filterCondition in filter.Conditions ?? [])
            {
                foreach (var property in GetAllUsedProperties(filterCondition, schema))
                {
                    yield return property;
                }
            }
        }
    }
    
    private void FlattenSchema(IEnumerable<Property> properties, string? parentPath = null)
    {
        foreach (var property in properties)
        {
            var currentPath = string.IsNullOrEmpty(parentPath) 
                ? property.Name 
                : $"{parentPath}.{property.Name}";
            
            _schema.TryAdd(currentPath.ToLower(), property);

            if (property.Properties.Any())
            {
                FlattenSchema(property.Properties, currentPath);
            }
        }
    }
    
    private static Filter NormalizeFilterPaths(Filter filter, string? parentPath = null)
    {
        var transformedFilter = new Filter
        {
            Operator = filter.Operator,
            Property = (BuildPropertyPath(filter.Property, parentPath) ?? string.Empty).ToLower(),
            Values = filter.Values,
            Parameters = filter.Parameters,
            Conditions = new List<Filter>()
        };

        var childContext = parentPath;
        if (filter.Operator == OperatorType.Split && !string.IsNullOrEmpty(filter.Property))
        {
            childContext = string.IsNullOrEmpty(parentPath) 
                ? filter.Property 
                : $"{parentPath}.{filter.Property}";
        }

        if (filter.Conditions?.Count > 0)
        {
            foreach (var condition in filter.Conditions)
            {
                transformedFilter.Conditions.Add(NormalizeFilterPaths(condition, childContext));
            }
        }

        return transformedFilter;
    }
    
    private static string? BuildPropertyPath(string? propertyName, string? parentPath)
    {
        if (string.IsNullOrEmpty(propertyName))
            return propertyName;

        return string.IsNullOrEmpty(parentPath) 
            ? propertyName 
            : $"{parentPath}.{propertyName}";
    }
}