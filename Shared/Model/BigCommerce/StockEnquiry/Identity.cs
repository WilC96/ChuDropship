using System.Text.Json.Serialization;

namespace Shared.Model.BigCommerce.StockEnquiry;

[Serializable]
public record Identity
{
    [JsonPropertyName("sku")]
    public string Sku { get; set; } = default!;

    [JsonPropertyName("variant_id")]
    public int VariantId { get; set; }

    [JsonPropertyName("product_id")]
    public int ProductId { get; set; }
}
