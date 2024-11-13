using SqlKata;
using SqlKata.Compilers;

namespace ConsoleAppUtil.FilterOnNestedObject.Models;

public static class QueryExtensions
{   
    public static Dictionary<string, SqlResult> ApplyFilter(this Query query, FilterCondition? filter, IDictionary<string, JoinDefinition> join)
    {
        var compiler = new SqlServerCompiler();
        var table = (query.Clauses.First(c => c is FromClause) as FromClause)!.Table;
        
        if (filter is null)
        {
            return new Dictionary<string, SqlResult>
            {
                { table, compiler.Compile(query) }
            };
        }

        var queries = new Dictionary<string, Query> { { table, query } };
        ApplyFilter(query, filter, queries, join);
        
        return queries
            .Select(kvp => (kvp.Key, Value: compiler.Compile(kvp.Value)))
            .ToDictionary(k => k.Key, v => v.Value);
    }

    private static void ApplyFilter(Query query, FilterCondition filter, Dictionary<string, Query> queries, IDictionary<string, JoinDefinition> join)
    {
        switch (filter.Operator)
        {
            case OperatorType.And:
            {
                foreach (var condition in filter.Conditions)
                {
                    ApplyAndValueOperators(query, condition);
                    ApplyFilter(query, condition, queries, join);
                }

                break;
            }
            case OperatorType.Or:
            {
                foreach (var condition in filter.Conditions)
                {
                    ApplyOrValueOperators(query, condition);
                    ApplyFilter(query, condition, queries, join);
                }

                break;
            }
            case OperatorType.Split:
            {
                var joinDefinition = join[filter.Property!];
                var subQuery = new Query(filter.Property).Join(
                    table: joinDefinition.Table,
                    first: joinDefinition.LeftColumn,
                    second: joinDefinition.RightColumn
                );
                
                foreach (var condition in filter.Conditions)
                {
                    ApplyFilter(subQuery, condition, queries, join);
                }
                
                queries.Add(filter.Property!, subQuery);
                break;
            }
        }
    }

    private static void ApplyAndValueOperators(Query query, FilterCondition filter)
    {
        if (IsGroupOperator(filter)) return;
        
        _ = filter.Operator switch
        {
            OperatorType.In => query.WhereIn(filter.Property, filter.Values),
            OperatorType.NotIn => query.WhereNotIn(filter.Property, filter.Values),
            OperatorType.Between => query.WhereBetween(filter.Property, filter.GetFirstValue(), filter.GetLastValue()),
            OperatorType.LessThan => query.Where(filter.Property, "<", filter.GetFirstValue()),
            OperatorType.LessOrEquals => query.Where(filter.Property, "<=", filter.GetFirstValue()),
            OperatorType.GreaterThan => query.Where(filter.Property, ">", filter.GetFirstValue()),
            OperatorType.GreaterOrEquals => query.Where(filter.Property, ">=", filter.GetFirstValue()),
            OperatorType.Equal => query.Where(filter.Property, filter.GetFirstValue()),
            OperatorType.NotEqual => query.WhereNot(filter.Property, filter.Values),
            OperatorType.IsNull => query.WhereNull(filter.Property),
            OperatorType.IsNotNull => query.WhereNotNull(filter.Property),
            OperatorType.Like => query.WhereLike(filter.Property, $"%{filter.GetFirstValue()}%"),
            OperatorType.NotLike => query.WhereNotLike(filter.Property, $"%{filter.GetFirstValue()}%"),

            _ => throw new InvalidOperationException()
        };
    }

    private static void ApplyConditionalOperators(Query query, FilterCondition filter, bool isOrOperator)
    {
        _ = filter.Operator switch
        {
            OperatorType.In when isOrOperator => query.OrWhereIn(filter.Property, filter.Values),
            OperatorType.In => query.WhereIn(filter.Property, filter.Values),
            
            OperatorType.NotIn when isOrOperator => query.OrWhereNotIn(filter.Property, filter.Values),
            OperatorType.NotIn => query.WhereNotIn(filter.Property, filter.Values),
            
            OperatorType.Between when isOrOperator => query.OrWhereBetween(filter.Property, filter.GetFirstValue(), filter.GetLastValue()),
            OperatorType.Between => query.WhereBetween(filter.Property, filter.GetFirstValue(), filter.GetLastValue()),
            
            OperatorType.LessThan when isOrOperator => query.OrWhere(filter.Property, "<", filter.GetFirstValue()),
            OperatorType.LessThan => query.Where(filter.Property, "<", filter.GetFirstValue()),
            
            OperatorType.LessOrEquals when isOrOperator => query.OrWhere(filter.Property, "<=", filter.GetFirstValue()),
            OperatorType.LessOrEquals => query.Where(filter.Property, "<=", filter.GetFirstValue()),
            
            OperatorType.GreaterThan when isOrOperator => query.OrWhere(filter.Property, ">", filter.GetFirstValue()),
            OperatorType.GreaterThan => query.Where(filter.Property, ">", filter.GetFirstValue()),
            
            OperatorType.GreaterOrEquals when isOrOperator => query.OrWhere(filter.Property, ">=", filter.GetFirstValue()),
            OperatorType.GreaterOrEquals => query.Where(filter.Property, ">=", filter.GetFirstValue()),
            
            OperatorType.Equal when isOrOperator => query.OrWhere(filter.Property, filter.GetFirstValue()),
            OperatorType.Equal => query.Where(filter.Property, filter.GetFirstValue()),
            
            OperatorType.NotEqual when isOrOperator => query.OrWhereNot(filter.Property, filter.Values),
            OperatorType.NotEqual => query.WhereNot(filter.Property, filter.Values),
            
            OperatorType.IsNull when isOrOperator => query.OrWhereNull(filter.Property),
            OperatorType.IsNull => query.WhereNull(filter.Property),
            
            OperatorType.IsNotNull when isOrOperator => query.OrWhereNotNull(filter.Property),
            OperatorType.IsNotNull => query.WhereNotNull(filter.Property),
            
            OperatorType.Like when isOrOperator => query.OrWhereLike(filter.Property, $"%{filter.GetFirstValue()}%"),
            OperatorType.Like => query.WhereLike(filter.Property, $"%{filter.GetFirstValue()}%"),
            
            OperatorType.NotLike when isOrOperator => query.OrWhereNotLike(filter.Property, $"%{filter.GetFirstValue()}%"),
            OperatorType.NotLike => query.WhereNotLike(filter.Property, $"%{filter.GetFirstValue()}%"),

            _ => throw new InvalidOperationException()
        };
    }
    
    private static void ApplyOrValueOperators(Query query, FilterCondition filter)
    {
        if (IsGroupOperator(filter)) return;
        
        _ = filter.Operator switch
        {
            OperatorType.In => query.OrWhereIn(filter.Property, filter.Values),
            OperatorType.NotIn => query.OrWhereNotIn(filter.Property, filter.Values),
            OperatorType.Between => query.OrWhereBetween(filter.Property, filter.GetFirstValue(), filter.GetLastValue()),
            OperatorType.LessThan => query.OrWhere(filter.Property, "<", filter.GetFirstValue()),
            OperatorType.LessOrEquals => query.OrWhere(filter.Property, "<=", filter.GetFirstValue()),
            OperatorType.GreaterThan => query.OrWhere(filter.Property, ">", filter.GetFirstValue()),
            OperatorType.GreaterOrEquals => query.OrWhere(filter.Property, ">=", filter.GetFirstValue()),
            OperatorType.Equal => query.OrWhere(filter.Property, filter.GetFirstValue()),
            OperatorType.NotEqual => query.OrWhereNot(filter.Property, filter.Values),
            OperatorType.IsNull => query.OrWhereNull(filter.Property),
            OperatorType.IsNotNull => query.OrWhereNotNull(filter.Property),
            OperatorType.Like => query.OrWhereLike(filter.Property, $"%{filter.GetFirstValue()}%"),
            OperatorType.NotLike => query.OrWhereNotLike(filter.Property, $"%{filter.GetFirstValue()}%"),

            _ => throw new InvalidOperationException()
        };
    }

    private static bool IsGroupOperator(FilterCondition filter)
        => filter.Operator is OperatorType.And or OperatorType.Or or OperatorType.Split;
}