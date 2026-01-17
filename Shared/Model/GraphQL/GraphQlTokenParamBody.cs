using System.Text.Json.Serialization;

namespace Shared.Model.GraphQL;

public sealed record GraphQlTokenParamBody
{
    [JsonPropertyName("allowed_cors_origins")]
    public string[] AllowedCorsOrigins { get; set; } = default!;

    [JsonPropertyName("channel_id")]
    public int ChannelId { get; set; }

    [JsonPropertyName("expires_at")]
    public int ExpiresAt { get; set; }
}
