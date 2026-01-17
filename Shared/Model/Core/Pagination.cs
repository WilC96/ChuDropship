using System.Text.Json.Serialization;

namespace Shared.Model.Core;

public class Pagination
{
    [JsonPropertyName("total")]
    public int? Total { get; set; }

    [JsonPropertyName("count")]
    public int? Count { get; set; }

    [JsonPropertyName("per_page")]
    public int? PerPage { get; set; }

    [JsonPropertyName("current_page")]
    public int? CurrentPage { get; set; }

    [JsonPropertyName("total_pages")]
    public int? TotalPages { get; set; }

    [JsonPropertyName("links")]
    public Admin? Links { get; set; }

    [JsonPropertyName("too_many")]
    public bool TooMany { get; set; }
}
