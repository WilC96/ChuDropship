using System.Text.Json.Serialization;

namespace Shared.Model.GraphQL;

public sealed record GraphQlBcToken
{
    [JsonPropertyName("token")]
    public string? Token { get; set; }
}
