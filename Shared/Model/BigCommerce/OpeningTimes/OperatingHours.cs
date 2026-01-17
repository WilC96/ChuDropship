using System.Text.Json.Serialization;

namespace Shared.Model.BigCommerce.OpeningTimes;

[Serializable]
public record OperatingHours
{
    [JsonPropertyName("sunday")]
    public DailyOpening? Sunday { get; set; }

    [JsonPropertyName("monday")]
    public DailyOpening? Monday { get; set; }

    [JsonPropertyName("tuesday")]
    public DailyOpening? Tuesday { get; set; }

    [JsonPropertyName("wednesday")]
    public DailyOpening? Wednesday { get; set; }

    [JsonPropertyName("thursday")]
    public DailyOpening? Thursday { get; set; }

    [JsonPropertyName("friday")]
    public DailyOpening? Friday { get; set; }

    [JsonPropertyName("saturday")]
    public DailyOpening? Saturday { get; set; }
}

public enum DayOfWeekEnum
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}
