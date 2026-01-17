using System.Text.Json.Serialization;

namespace Shared.Model.Core;

public class TransactionResponse
{
    [JsonPropertyName("transaction_id")]
    public string? TransactionId { get; set; }
}
