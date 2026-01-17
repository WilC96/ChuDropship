using System.Text.Json.Serialization;

namespace Shared.Model.BigCommerce.OpeningTimes;

//https://bigcommerce.stoplight.io/docs/api-beta-buy-online-pick-up-in-store/api-reference/locations/schemas/location-response
[Serializable]
public record Location
{
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    [JsonPropertyName("code")]
    public string? Code { get; set; }

    [JsonPropertyName("label")]
    public string? Label { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("managed_by_external_source")]
    public bool ManagedByExternalSource { get; set; }

    [JsonPropertyName("type_id")]
    public string? TypeId { get; set; }

    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }

    [JsonPropertyName("operating_hours")]
    public OperatingHours OperatingHours { get; set; } = default!;

    [JsonPropertyName("time_zone")]
    public string? TimeZone { get; set; }

    [JsonPropertyName("address")]
    public LocationAddress Address { get; set; } = default!;

    [JsonPropertyName("storefront_visibility")]
    public bool StorefrontVisibility { get; set; }

    [JsonPropertyName("special_hours")]
    public List<SpecialHours> SpecialHours { get; set; } = default!;
}
