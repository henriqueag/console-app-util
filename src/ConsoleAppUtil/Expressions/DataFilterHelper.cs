using System.Collections;
using System.Text.RegularExpressions;
using LinqKit;

namespace ConsoleAppUtil.Expressions;

public static class DataFilterHelper
{
    public static IEnumerable<IDictionary<string, object?>> ApplyFilter(this IEnumerable<IDictionary<string, object?>> rawData, BusinessObjectFilter? filter)
    {
        if (filter is null)
        {
            return rawData;
        }
        
        var query = ApplyAnd(PredicateBuilder.New<IDictionary<string, object?>>(), filter);
        var result = rawData.Where(query).ToList();

        return result;
    }
    
    private static ExpressionStarter<IDictionary<string, object?>> ApplyAnd(ExpressionStarter<IDictionary<string, object?>> query, BusinessObjectFilter filter)
    {
        return filter.Operator switch
        {
            FilterOperators.And => query.And(filter.Conditions.Aggregate(PredicateBuilder.New<IDictionary<string, object?>>(), ApplyAnd)),
            FilterOperators.Or => query.And(filter.Conditions.Aggregate(PredicateBuilder.New<IDictionary<string, object?>>(), ApplyOr)),

            FilterOperators.In => query.And(row => In(row, filter)),
            FilterOperators.NotIn => query.And(row => !In(row, filter)),
            FilterOperators.Between => query.And(row => Between(row, filter)),
            
            FilterOperators.LessThan => query.And(row => LessThan(row, filter)),
            FilterOperators.GreaterThan => query.And(row => !LessOrEquals(row, filter)),
            FilterOperators.LessOrEquals => query.And(row => LessOrEquals(row, filter)),
            FilterOperators.GreaterOrEquals => query.And(row => !LessThan(row, filter)),
            FilterOperators.Equal => query.And(row => Equal(row, filter)),
            FilterOperators.NotEqual => query.And(row => !Equal(row, filter)),
            FilterOperators.IsNull => query.And(row => IsNull(row, filter)),
            FilterOperators.IsNotNull => query.And(row => !IsNull(row, filter)),
            FilterOperators.Like => query.And(row => Like(row, filter)),
            FilterOperators.NotLike => query.And(row => !Like(row, filter)),

            _ => throw new InvalidOperationException("Operator inválido")
        };
    }

    private static ExpressionStarter<IDictionary<string, object?>> ApplyOr(ExpressionStarter<IDictionary<string, object?>> query, BusinessObjectFilter filter)
    {
        return filter.Operator switch
        {
            FilterOperators.And => query.Or(filter.Conditions.Aggregate(PredicateBuilder.New<IDictionary<string, object?>>(), ApplyAnd)),
            FilterOperators.Or => query.Or(filter.Conditions.Aggregate(PredicateBuilder.New<IDictionary<string, object?>>(), ApplyOr)),

            FilterOperators.In => query.Or(row => In(row, filter)),
            FilterOperators.NotIn => query.Or(row => !In(row, filter)),
            FilterOperators.Between => query.Or(row => Between(row, filter)),
            
            FilterOperators.LessThan => query.Or(row => LessThan(row, filter)),
            FilterOperators.GreaterThan => query.Or(row => !LessOrEquals(row, filter)),
            FilterOperators.LessOrEquals => query.Or(row => LessOrEquals(row, filter)),
            FilterOperators.GreaterOrEquals => query.Or(row => !LessThan(row, filter)),
            FilterOperators.Equal => query.Or(row => Equal(row, filter)),
            FilterOperators.NotEqual => query.Or(row => !Equal(row, filter)),
            FilterOperators.IsNull => query.Or(row => IsNull(row, filter)),
            FilterOperators.IsNotNull => query.Or(row => !IsNull(row, filter)),
            FilterOperators.Like => query.Or(row => Like(row, filter)),
            FilterOperators.NotLike => query.Or(row => !Like(row, filter)),
            
            _ => throw new InvalidOperationException("Operator inválido")
        };
    }

    private static bool In(IDictionary<string, object?> row, BusinessObjectFilter filter)
    {
        if (string.IsNullOrEmpty(filter.Property) || !row.TryGetValue(filter.Property, out var value)) return false;
        if (value is not IComparable toFindValue) return false;
        if (filter.Values is not IEnumerable toSearchEnumerable) return false;

        foreach (var item in toSearchEnumerable)
        {
            if (item is IComparable itemComparable && itemComparable.CompareTo(toFindValue) == 0)
            {
                return true;
            }
        }

        return false;
    }

    private static bool LessThan(IDictionary<string, object?> row, BusinessObjectFilter filter)
    {
        if (string.IsNullOrEmpty(filter.Property) || !row.TryGetValue(filter.Property, out var value)) return false;

        var toFilterValue = filter.Values.First();

        if (value is IComparable rowValueComparable && toFilterValue is IComparable toFilterValueComparable)
        {
            return rowValueComparable.CompareTo(toFilterValueComparable) < 0;
        }

        return false;
    }

    private static bool Between(IDictionary<string, object?> row, BusinessObjectFilter filter)
    {
        if (string.IsNullOrEmpty(filter.Property) || !row.TryGetValue(filter.Property, out var value)) return false;
        if (value is not IComparable valueComparable) return false;
        if (filter.Values.First() is not IComparable startValue) return false;
        if (filter.Values.Last() is not IComparable endValue) return false;

        return startValue.CompareTo(valueComparable) <= 0 && endValue.CompareTo(valueComparable) >= 0;
    }
    
    private static bool LessOrEquals(IDictionary<string, object?> row, BusinessObjectFilter filter)
    {
        if (string.IsNullOrEmpty(filter.Property) || !row.TryGetValue(filter.Property, out var value)) return false;

        var toFilterValue = filter.Values.First();

        if (value is IComparable valueComparable && toFilterValue is IComparable toFilterValueComparable)
        {
            return valueComparable.CompareTo(toFilterValueComparable) <= 0;
        }

        return false;
    }

    private static bool Equal(IDictionary<string, object?> row, BusinessObjectFilter filter)
    {
        return !string.IsNullOrEmpty(filter.Property)
               && row.TryGetValue(filter.Property, out var value)
               && value?.Equals(filter.Values.First()) == true;
    }

    private static bool IsNull(IDictionary<string, object?> row, BusinessObjectFilter filter)
    {
        return string.IsNullOrEmpty(filter.Property)
               || !row.TryGetValue(filter.Property, out var value)
               || value is null;
    }

    private static bool Like(IDictionary<string, object?> row, BusinessObjectFilter filter)
    {
        if (string.IsNullOrEmpty(filter.Property) || !row.TryGetValue(filter.Property, out var value)) return false;
        if (value is not string toSearch) return false;
        if (filter.Values.First() is not string toFind) return false;

        var replaced = new Regex(@"\.|\$|\^|\{|\[|\(|\||\)|\*|\+|\?|\\", RegexOptions.None, TimeSpan.FromSeconds(1))
            .Replace(toFind, ch => @"\" + ch)
            .Replace('_', '.')
            .Replace("%", ".*");
        
        var isMatch = new Regex(replaced, RegexOptions.Singleline | RegexOptions.IgnoreCase, TimeSpan.FromSeconds(1))
            .IsMatch(toSearch);

        return isMatch;
    }
}