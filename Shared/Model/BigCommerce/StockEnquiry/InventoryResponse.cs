using System.Text.Json.Serialization;

namespace Shared.Model.BigCommerce.StockEnquiry;

[Serializable]
public record InventoryResponse
{
    [JsonPropertyName("identity")]
    public Identity Identity { get; set; } = default!;

    [JsonPropertyName("available_to_sell")]
    public int AvailableToSell { get; set; }

    [JsonPropertyName("total_inventory_onhand")]
    public int TotalInventoryOnHand { get; set; }

    [JsonPropertyName("settings")]
    public Settings Settings { get; set; } = default!;
}
