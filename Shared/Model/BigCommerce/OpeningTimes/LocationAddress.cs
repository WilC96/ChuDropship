using System.Text.Json.Serialization;

namespace Shared.Model.BigCommerce.OpeningTimes;

[Serializable]
public record LocationAddress
{
    [JsonPropertyName("address1")]
    public string? Address1 { get; set; }

    [JsonPropertyName("address2")]
    public string? Address2 { get; set; }

    [JsonPropertyName("city")]
    public string? City { get; set; }

    [JsonPropertyName("state")]
    public string? State { get; set; }

    [JsonPropertyName("zip")]
    public string? Zip { get; set; }

    [JsonPropertyName("email")]
    public string? Email { get; set; }

    [JsonPropertyName("phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("geo_coordinates")]
    public GeoCoordinates? GeoCoordinates { get; set; }

    [JsonPropertyName("country_code")]
    public string? CountryCode { get; set; }
}
