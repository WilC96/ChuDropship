using Newtonsoft.Json;

namespace Shared.Model.Interlink;

public class InterlinkError
{
    [JsonProperty("errorMessage")]
    public String? _errorMessage { get; set; }

    [JsonProperty("message")]
    public String? _message { get; set; }

    [JsonIgnore]
    public String? Message => String.IsNullOrWhiteSpace(_errorMessage) ? _message : _errorMessage;

    [JsonProperty("causedBy")]
    public String[]? Details { get; set; }


    [JsonProperty("httpStatusCode")]
    public Int32? HttpStatusCode { get; set; }
}
