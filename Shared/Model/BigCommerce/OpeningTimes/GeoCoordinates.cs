using System.Text.Json.Serialization;

namespace Shared.Model.BigCommerce.OpeningTimes;

[Serializable]
public record GeoCoordinates
{
    [JsonPropertyName("latitude")]
    public double? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double? Longitude { get; set; }
}
