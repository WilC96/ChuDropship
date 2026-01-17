using Newtonsoft.Json;

namespace Shared.Model.Interlink.Direct;

public record DirectCustomerOrderSearchResponse
{
    [JsonProperty("cNum")]
    public string? CustomerNumber { get; set; }

    [JsonProperty("custName")]
    public string? CustomerName { get; set; }

    [JsonProperty("orderRef")]
    public string? OrderReference { get; set; }

    [JsonProperty("orderStatus")]
    public string? StatusCode { get; set; }

    [JsonProperty("orderType")]
    public string? OrderType { get; set; }

    [JsonProperty("orderDate")]
    public DateTime? OrderDate { get; set; }

    [JsonProperty("orderValue")]
    public double? OrderValue { get; set; }

    [JsonProperty("orderUnits")]
    public int? OrderUnits { get; set; }
}
