using System.Text.Json.Serialization;
using ConsoleAppUtil.FilterOnNestedObject.BusinessObject;

namespace ConsoleAppUtil.FilterOnNestedObject.Models;

public class OrderItem
{
    public const string TableName = "OrderItems";
    
    [JsonIgnore]
    public int Id { get; set; }
    
    [JsonPropertyName("order_id"), SchemaProperty("OrderId", "number")]
    public int OrderId { get; init; }

    [JsonPropertyName("item_id"), SchemaProperty("ItemId", "number")]
    public int ItemId { get; init; }

    [JsonPropertyName("product_id"), SchemaProperty("ProductId", "number")]
    public int ProductId { get; init; }

    [JsonPropertyName("quantity"), SchemaProperty("Quantity", "number")]
    public int Quantity { get; init; }

    [JsonPropertyName("list_price"), SchemaProperty("ListPrice", "number")]
    public double ListPrice { get; init; }

    [JsonPropertyName("discount"), SchemaProperty("Discount", "number")]
    public double Discount { get; init; }
}