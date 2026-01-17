using System.Text.Json.Serialization;

namespace Shared.Model.BigCommerce.StockEnquiry;

[Serializable]
public record Settings
{
    [JsonPropertyName("safety_stock")]
    public int SafetyStock { get; set; }

    [JsonPropertyName("is_in_stock")]
    public bool IsInStock { get; set; }

    [JsonPropertyName("warning_level")]
    public int WarningLevel { get; set; }

    [JsonPropertyName("bin_picking_number")]
    public string BinPickingNumber { get; set; } = default!;
}
