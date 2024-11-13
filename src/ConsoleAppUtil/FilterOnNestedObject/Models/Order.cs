using System.Text.Json.Serialization;
using ConsoleAppUtil.FilterOnNestedObject.BusinessObject;

namespace ConsoleAppUtil.FilterOnNestedObject.Models;

public class Order
{
    public const string TableName = "Orders";

    [JsonPropertyName("order_id"), SchemaProperty("OrderId", "number")]
    public int OrderId { get; init; }

    [JsonPropertyName("customer_id"), SchemaProperty("CustomerId", "number")]
    public int CustomerId { get; init; }

    [JsonPropertyName("order_status"), SchemaProperty("OrderStatus", "number")]
    public int OrderStatus { get; init; }

    [JsonPropertyName("order_date"), SchemaProperty("OrderDate", "date")]
    public DateTime OrderDate { get; init; }

    [JsonPropertyName("required_date"), SchemaProperty("RequiredDate", "date")]
    public DateTime RequiredDate { get; init; }

    [JsonPropertyName("shipped_date"), SchemaProperty("ShippedDate", "date")]
    public DateTime ShippedDate { get; init; }

    [JsonPropertyName("store_id"), SchemaProperty("StoreId", "number")]
    public int StoreId { get; init; }

    [JsonPropertyName("staff_id"), SchemaProperty("StaffId", "number")]
    public int StaffId { get; init; }
    
    [JsonIgnore]
    public virtual Customer Customer { get; init; } = null!;
    
    [JsonPropertyName("order_items")]
    [SchemaProperty("OrderItems", "array", typeof(OrderItem), TableName, $"{TableName}.{nameof(OrderId)}", $"{OrderItem.TableName}.{nameof(OrderItem.OrderId)}")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = [];
}