using System.Text.Json.Serialization;

namespace Shared.Model.DTOs.OpeningTimes;

public record OpenClosedCallbackDto
{
    [JsonPropertyName("dayOfWeek")]
    public string DayOfWeek { get; set; } = default!;

    [JsonPropertyName("isClosed")]
    public bool IsClosed { get; set; } = default!;
}
