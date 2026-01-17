using System.Text.Json.Serialization;

namespace Shared.Model.BigCommerce.OpeningTimes;

[Serializable]
public record DailyOpening
{
    [JsonPropertyName("open")]
    public bool Open { get; set; }

    [JsonPropertyName("opening")]
    public string? Opening { get; set; }

    [JsonPropertyName("closing")]
    public string? Closing { get; set; }
}
