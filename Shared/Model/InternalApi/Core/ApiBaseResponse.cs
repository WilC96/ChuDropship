using System.Text.Json.Serialization;

namespace Shared.Model.InternalApi.Core;

public record ApiBaseResponse<T> where T : class
{
    [JsonPropertyName("success")]
    public bool Success { get; init; }

    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonPropertyName("data")]
    public T? Data { get; init; }

    [JsonPropertyName("dataList")]
    public List<T>? DataList { get; init; }
}
