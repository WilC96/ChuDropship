using System.Text.Json.Serialization;

namespace Shared.Model.BigCommerce.OpeningTimes;

//https://bigcommerce.stoplight.io/docs/api-beta-buy-online-pick-up-in-store/api-reference/locations/operations/list-store-v-3-inventory-location-metafields
[Serializable]
public record LocationMetafields
{
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    [JsonPropertyName("key")]
    public string? Key { get; set; }

    [JsonPropertyName("value")]
    public string? Value { get; set; }

    [JsonPropertyName("namespace")]
    public string? Namespace { get; set; }

    [JsonPropertyName("permission_set")]
    public string? PermissionSet { get; set; }

    [JsonPropertyName("resource_type")]
    public string? ResourceType { get; set; }

    [JsonPropertyName("resource_id")]
    public int ResourceId { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("date_created")]
    public string? DateCreated { get; set; }

    [JsonPropertyName("date_modified")]
    public string? DateModified { get; set; }
}
