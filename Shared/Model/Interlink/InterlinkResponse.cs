using Newtonsoft.Json;

namespace Shared.Model.Interlink
{
    public class InterlinkResponse<T>
    {
        [JsonProperty("error")]
        public InterlinkError? Error { get; set; }

        [JsonProperty("data")]
        public T? Data { get; set; }
    }
}
