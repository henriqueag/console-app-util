using System.Text.Json.Serialization;
using ConsoleAppUtil.FilterOnNestedObject.BusinessObject;

namespace ConsoleAppUtil.FilterOnNestedObject.Models;

public class Customer
{
    public const string TableName = "Customers";
    
    [JsonPropertyName("customer_id"), SchemaProperty("CustomerId", "number")]
    public int CustomerId { get; init; }

    [JsonPropertyName("first_name"), SchemaProperty("FirstName", "string")]
    public string FirstName { get; init; } = null!;

    [JsonPropertyName("last_name"), SchemaProperty("LastName", "string")]
    public string LastName { get; init; } = null!;

    [JsonPropertyName("phone"), SchemaProperty("Phone", "string")]
    public string Phone { get; init; } = null!;

    [JsonPropertyName("email"), SchemaProperty("Email", "string")]
    public string Email { get; init; } = null!;

    [JsonPropertyName("street"), SchemaProperty("Street", "string")]
    public string Street { get; init; } = null!;

    [JsonPropertyName("city"), SchemaProperty("City", "string")]
    public string City { get; init; } = null!;

    [JsonPropertyName("state"), SchemaProperty("State", "string")]
    public string State { get; init; } = null!;

    [JsonPropertyName("zip_code"), SchemaProperty("ZipCode", "string")]
    public string ZipCode { get; init; } = null!;

    [JsonPropertyName("orders")]
    [SchemaProperty("Orders", "array", typeof(Order), TableName, $"{TableName}.{nameof(CustomerId)}", $"{Order.TableName}.{nameof(Order.CustomerId)}")]
    public virtual ICollection<Order> Orders { get; set; } = [];
}