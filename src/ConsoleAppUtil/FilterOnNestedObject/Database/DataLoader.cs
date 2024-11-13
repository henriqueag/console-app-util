using System.Text.Json;
using System.Text.Json.Nodes;
using ConsoleAppUtil.FilterOnNestedObject.Models;

namespace ConsoleAppUtil.FilterOnNestedObject.Database;

public static class DataLoader
{
    private static JsonNode? s_data;
    private static JsonNode? s_filters;

    public static JsonNode Filters
    {
        get
        {
            if (s_filters is not null)
            {
                return s_filters;
            }

            var jsonStr = File.ReadAllText(@"FilterOnNestedObject\DataSample\filters.json");
            s_filters = JsonSerializer.Deserialize<JsonNode>(jsonStr)!;
            return s_filters;
        }
    }
    
    private static JsonNode Data
    {
        get
        {
            if (s_data is not null)
            {
                return s_data;
            }

            var jsonStr = File.ReadAllText(@"FilterOnNestedObject\DataSample\data.json");
            s_data = JsonSerializer.Deserialize<JsonNode>(jsonStr)!;
            return s_data;
        }
    }

    public static IEnumerable<Customer> LoadCustomers()
    {
        var customers = Data["customers"].Deserialize<IEnumerable<Customer>>() ?? [];
        return customers;
    }
    
    public static IEnumerable<Order> LoadOrders()
    {
        var orders = (Data["orders"].Deserialize<IEnumerable<Order>>() ?? []).DistinctBy(x => x.OrderId);
        return orders;
    }

    public static IEnumerable<OrderItem> LoadOrderItems()
    {
        var orderItems = Data["order_items"].Deserialize<IEnumerable<OrderItem>>() ?? [];
        var id = 1;
        foreach (var orderItem in orderItems)
        {
            orderItem.Id = id;
            id++;
        }
        return orderItems;
    }
}