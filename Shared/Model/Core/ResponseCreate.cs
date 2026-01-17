using System.Text.Json.Serialization;

namespace Shared.Model.Core;

public class ResponseCreate<T> where T : class
{
    [JsonPropertyName("data")]
    public T Data { get; set; } = default!;

    [JsonPropertyName("meta")]
    public Meta? Meta { get; set; }
}
