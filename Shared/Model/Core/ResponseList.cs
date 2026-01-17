using System.Text.Json.Serialization;

namespace Shared.Model.Core;

public class ResponseList<T> where T : class
{
    [JsonPropertyName("data")]
    public IEnumerable<T> Data { get; set; } = default!;

    [JsonPropertyName("meta")]
    public Meta? Meta { get; set; }
}
