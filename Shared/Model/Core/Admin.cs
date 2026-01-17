using System.Text.Json.Serialization;

namespace Shared.Model.Core;

public class Admin
{
    [JsonPropertyName("previous")]
    public string? Previous { get; set; }

    [JsonPropertyName("current")]
    public string? Current { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }
}
