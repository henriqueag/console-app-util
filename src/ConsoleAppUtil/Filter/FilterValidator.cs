using Bogus;
using FluentValidation;
using ValidationResult = FluentValidation.Results.ValidationResult;

namespace ConsoleAppUtil.Filter;

public class FilterValidator : AbstractValidator<Filter>
{
    private readonly Dictionary<string, Property> _schema = new();

    public FilterValidator()
    {
        
    }

    public override Task<ValidationResult> ValidateAsync(ValidationContext<Filter> context, CancellationToken cancellation = new CancellationToken())
    {
        var filter = TransformFilter(context.InstanceToValidate);
        var copyContext = context.CloneForChildValidator(filter);
        var filterValidator = new FilterDataValidator(_schema);
        return filterValidator.ValidateAsync(copyContext, cancellation);
    }

    private void PlanifySchema(IEnumerable<Property> properties, string? parentPath = null)
    {
        foreach (var property in properties)
        {
            var currentPath = string.IsNullOrEmpty(parentPath) 
                ? property.Name 
                : $"{parentPath}.{property.Name}";
            
            _schema.TryAdd(currentPath, property);

            if (property.Properties.Any())
            {
                PlanifySchema(property.Properties, currentPath);
            }
        }
    }
    
    // Método para transformar o filtro, atualizando as propriedades com caminhos completos
    private static Filter TransformFilter(Filter filter, string? parentPath = null)
    {
        // Cria uma cópia do filtro para não modificar o original
        var transformedFilter = new Filter
        {
            Operator = filter.Operator,
            Property = ResolvePropertyPath(filter.Property, parentPath),
            Values = filter.Values,
            Parameters = filter.Parameters,
            Conditions = new List<Filter>()
        };

        // Determina o contexto para as condições filhas
        var childContext = parentPath;
        if (filter.Operator == OperatorType.Split && !string.IsNullOrEmpty(filter.Property))
        {
            childContext = string.IsNullOrEmpty(parentPath) 
                ? filter.Property 
                : $"{parentPath}.{filter.Property}";
        }

        // Transforma recursivamente as condições filhas
        if (filter.Conditions?.Count > 0)
        {
            foreach (var condition in filter.Conditions)
            {
                transformedFilter.Conditions.Add(TransformFilter(condition, childContext));
            }
        }

        return transformedFilter;
    }
    
    // Método auxiliar para resolver o caminho da propriedade
    private static string? ResolvePropertyPath(string? propertyName, string? parentPath)
    {
        if (string.IsNullOrEmpty(propertyName))
            return propertyName;

        return string.IsNullOrEmpty(parentPath) 
            ? propertyName 
            : $"{parentPath}.{propertyName}";
    }
}


public class FilterDataValidator : AbstractValidator<Filter>
{
    private readonly Dictionary<string, Property> _schema = new();
    
    public FilterDataValidator(Dictionary<string, Property> schema)
    {
        _schema = schema;
    }

    private void ConfigureRules()
    {
        // O operador é obrigatório. != OperatorType.None
        RuleFor(x => x.Operator)
            .Must(x => x != OperatorType.None)
            .WithErrorCode("operator-required-none");
        
        /*
         * Operador And e Or:
         * - Filtro raiz precisa ser And ou Or
         * - Precisa ter no mínimo 1 condição
         */
        RuleFor(x => x.Conditions)
            .Must(x => x?.Count > 0)
            .When(x => x.Operator is OperatorType.And or OperatorType.Or)
            .WithErrorCode("minimum-one-condition-for-aggregate-operator");
        
        /*
         * Operador Split:
         * - Deve ter propriedade do tipo array vinculada a condição
         * - Deve ter pelo no máximo 1 condição com operador And ou Or
         */
        When(x => x.Operator == OperatorType.Split, () =>
        {
            RuleFor(x => x.Property)
                .NotEmpty()
                .WithErrorCode("split-operator-required-property");
            
            RuleFor(x => x.Property)
                .Must(BeArrayType)
                .When(x => !string.IsNullOrEmpty(x.Property))
                .WithErrorCode("split-operator-required-property-of-type-array");
            
            RuleFor(x => x.Conditions)
                .Must(BeAggregateCondition)
                .WithErrorCode("maximum-one-aggregate-condition-for-split-operator");
        });
        
        /*
         * Validação no filtro completo:
         * - Todas as propriedades que possue filter.isRequired=true precisam estar no filtro
         * - Os parâmetros do filtro não podem ter nomes iguais
         * - Os parâmetros do filtro não podem ter o mesmo nome que parâmetros do objeto de negócio
         */

        /*
         * Validações nas propriedades:
         * - O operador deve respeitar o tipo da propriedade
         * - O nome da propriedade não deve exceder o tamanho máximo
         * - A propriedade deve ser filtrável
         * - A propriedade deve ter parâmetros ou valores, nunca os dois
         */
    }
    
    private void ConfigureSplitOperatorRules()
    {
        
    }

    private bool BeArrayType(string? property)
    {
        return _schema.TryGetValue(property!, out var propertySchema) && propertySchema.Type == "array";
    }
    
    private static bool BeAggregateCondition(ICollection<Filter>? conditions)
    {
        conditions ??= new List<Filter>();
        
        return conditions.Count == 1 
            && conditions.First().Operator is OperatorType.And or OperatorType.Or;
    }
}