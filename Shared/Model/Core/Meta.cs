using System.Text.Json.Serialization;

namespace Shared.Model.Core;

public class Meta
{
    [JsonPropertyName("pagination")]
    public Pagination Pagination { get; set; } = default!;
}
