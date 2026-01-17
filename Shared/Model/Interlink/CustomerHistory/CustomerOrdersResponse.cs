using System.Text.Json.Serialization;

namespace Shared.Model.Interlink.CustomerHistory;

// Json response naming and descriptions from interlink not accurate
// We can make it as clear as possible in property names
// First index of ttOutputRow will be customer details - The rest is purchase history

public record CustomerOrdersResponse
{
    [JsonPropertyName("CustomerOrdersResponse")]
    public CustomerOrdersResponseFirstChild? CustomerDetailsResponseFirstChild { get; set; }
}

public record CustomerOrdersResponseFirstChild
{
    [JsonPropertyName("ttOutput")]
    public CustomerOrdersResponseSecondChild? CustomerDetailsResponseSecondChild { get; set; }
}

public record CustomerOrdersResponseSecondChild
{
    [JsonPropertyName("ttOutputRow")]
    public List<CustomerOrder>? TtOutputRow { get; set; }
}

public record CustomerOrder
{
    [JsonPropertyName("Seq")]
    public string? Seq { get; set; }

    [JsonPropertyName("OrderDate")]
    public string? OrderDate { get; set; }

    [JsonPropertyName("Channel")]
    public string? Channel { get; set; }

    [JsonPropertyName("TransRef")]
    public string? TransRef { get; set; }

    [JsonPropertyName("Sku")]
    public string? Sku { get; set; }

    [JsonPropertyName("SkuDesc")]
    public string? SkuDesc { get; set; }

    [JsonPropertyName("Qty")]
    public string? Qty { get; set; }

    [JsonPropertyName("LineValue")]
    public string? LineValue { get; set; }
}

public record CustomerOrderUsingDateTime
{
    [JsonPropertyName("Seq")]
    public string? Seq { get; set; }

    [JsonPropertyName("OrderDate")]
    public DateTime? OrderDate { get; set; }

    [JsonPropertyName("Channel")]
    public string? Channel { get; set; }

    [JsonPropertyName("TransRef")]
    public string? TransRef { get; set; }

    [JsonPropertyName("Sku")]
    public string? Sku { get; set; }

    [JsonPropertyName("SkuDesc")]
    public string? SkuDesc { get; set; }

    [JsonPropertyName("Qty")]
    public string? Qty { get; set; }

    [JsonPropertyName("LineValue")]
    public string? LineValue { get; set; }
}
