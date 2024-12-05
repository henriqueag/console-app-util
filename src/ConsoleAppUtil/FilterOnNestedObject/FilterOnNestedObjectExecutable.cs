using System.Data.SqlClient;
using ConsoleAppUtil.FilterOnNestedObject.BusinessObject;
using ConsoleAppUtil.FilterOnNestedObject.Database;
using ConsoleAppUtil.FilterOnNestedObject.Models;
using ConsoleAppUtil.Util;
using Dapper;
using SqlKata;

namespace ConsoleAppUtil.FilterOnNestedObject;

public class FilterOnNestedObjectExecutable : IExecutable
{
    public string ComponentName => Constants.ComponentName.FilterOnNestedObject;

    public Task ExecuteAsync()
    {
        var schema = SchemaPropertyHelper.BuildSchema(typeof(Customer)).ToList();
        var joinMap = SchemaPropertyHelper.FlattenJoinDefinitionMap(schema);
        
        var filter = FilterCondition.Deserialize(DataLoader.Filters["filter_1"]!.ToJsonString());
        
        var query = new Query("Customers");
        var sqlResults = query.ApplyFilter(filter, joinMap);
        
        var customerSql = sqlResults[Customer.TableName];
        var customers = ExecuteQuery<Customer>(customerSql.Sql, customerSql.NamedBindings);
        
        var orderSql = sqlResults[Order.TableName];
        var orders = ExecuteQuery<Order>(orderSql.Sql, orderSql.NamedBindings);
        
        var orderItemSql = sqlResults[OrderItem.TableName];
        var orderItems = ExecuteQuery<OrderItem>(orderItemSql.Sql, orderItemSql.NamedBindings);
        
        orders.ForEach(o => o.OrderItems = orderItems.Where(oi => oi.OrderId == o.OrderId).ToList());
        customers.ForEach(c => c.Orders = orders.Where(o => o.CustomerId == c.CustomerId).ToList());

        var result = new
        {
            queries = sqlResults
                .Select(kvp => (kvp.Key, Value: kvp.Value.Sql))
                .ToDictionary(tuple => tuple.Key, tuple => tuple.Value),
            data = customers
        };
        
        File.WriteAllText(@"FilterOnNestedObject\DataSample\filtered-data.json", result.ToJson());
        
        return Task.CompletedTask;
    }

    private static List<T> ExecuteQuery<T>(string query, object parameters)
    {
        const string connectionString = "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=filter_on_nested_object;User Id=sa;Password=admin";
        using var connection = new SqlConnection(connectionString);

        var data = (IEnumerable<IDictionary<string, object>>)connection.Query(query, parameters);

        var result = new List<T>();
        foreach (var row in data)
        {
            var instance = Activator.CreateInstance<T>()!;
            foreach (var key in row.Keys)
            {
                var property = instance.GetType().GetProperty(key);
                if (property != null)
                    property.SetValue(instance, row[key]);
            }
            result.Add(instance);
        }
        
        return result;
    }
}