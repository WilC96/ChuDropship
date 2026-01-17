using System.Text.Json.Serialization;

namespace Shared.Model.DTOs.OpeningTimes;

public record HoursCallbackDto
{
    [JsonPropertyName("dayOfWeek")]
    public string DayOfWeek { get; set; } = default!;

    [JsonPropertyName("hours")]
    public string Hours { get; set; } = default!;

    [JsonPropertyName("isOpening")]
    public bool IsOpening { get; set; }
}
