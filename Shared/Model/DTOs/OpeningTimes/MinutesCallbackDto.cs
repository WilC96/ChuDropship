using System.Text.Json.Serialization;

namespace Shared.Model.DTOs.OpeningTimes;

public record MinutesCallbackDto
{
    [JsonPropertyName("dayOfWeek")]
    public string DayOfWeek { get; set; } = default!;

    [JsonPropertyName("minutes")]
    public string Minutes { get; set; } = default!;

    [JsonPropertyName("isOpening")]
    public bool IsOpening { get; set; }
}
