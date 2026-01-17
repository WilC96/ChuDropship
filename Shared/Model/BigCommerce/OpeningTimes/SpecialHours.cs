using System.Text.Json.Serialization;

namespace Shared.Model.BigCommerce.OpeningTimes;

[Serializable]
public record SpecialHours
{
    [JsonIgnore]
    public Guid Id { get; set; }

    public SpecialHours()
    {
        Id = Guid.NewGuid();
    }

    [JsonPropertyName("label")]
    public string? Label { get; set; }

    [JsonPropertyName("date")]
    public string? Date { get; set; }

    [JsonPropertyName("open")]
    public bool Open { get; set; }

    [JsonPropertyName("opening")]
    public string? Opening { get; set; }

    [JsonPropertyName("closing")]
    public string? Closing { get; set; }

    [JsonPropertyName("all_day")]
    public bool AllDay { get; set; }

    [JsonPropertyName("annual")]
    public bool Annual { get; set; }

    [JsonIgnore]
    public DateTime? DateT
    {
        get
        {
            if (DateTime.TryParse(Date + "", out DateTime result))
            {
                return result;
            }

            return null;
        }
    }
}
