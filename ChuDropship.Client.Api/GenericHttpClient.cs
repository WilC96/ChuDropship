using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text;
namespace ChuDropship.Client.Api;

public abstract class GenericHttpClient
{
    public virtual async ValueTask<T?> InvokeAsync<T>(HttpMethod httpMethod, string apiAction, CancellationToken ct, Dictionary<string, string>? queryStringData = null, object? postData = null)
    {
        string requestUrl = BuildRequestUrl(apiAction, queryStringData);

        HttpRequestMessage request = CreateRequest(httpMethod, requestUrl, postData);

        return await HandleResponse<T>(request, ct);
    }

    public virtual async ValueTask<bool> InvokeNoContentAsync(HttpMethod httpMethod, string apiAction, CancellationToken ct, Dictionary<string, string>? queryStringData = null, object? postData = null)
    {
        string requestUrl = BuildRequestUrl(apiAction, queryStringData);

        HttpRequestMessage request = CreateRequest(httpMethod, requestUrl, postData);

        return await HandleNoContentResponse(request, ct);
    }

    protected abstract ValueTask<bool> HandleNoContentResponse(HttpRequestMessage request, CancellationToken ct);

    protected abstract ValueTask<T?> HandleResponse<T>(HttpRequestMessage request, CancellationToken ct);

    private string BuildRequestUrl(string apiAction, Dictionary<string, string>? queryStringData)
    {
        string requestUrl = apiAction;

        if (queryStringData != null && queryStringData.Count > 0)
        {
            var queryString = string.Join("&", queryStringData.Select(kv => $"{kv.Key}={kv.Value}"));
            requestUrl += $"?{queryString}";
        }

        return requestUrl;
    }

    private HttpRequestMessage CreateRequest(HttpMethod httpMethod, string requestUrl, object? postData)
    {
        HttpRequestMessage request = new(httpMethod, requestUrl);

        if (postData != null)
        {
            string jsonFromPostData = JsonSerializer.Serialize(postData, new JsonSerializerOptions
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            request.Content = new StringContent(jsonFromPostData, Encoding.UTF8, "application/json");
        }

        return request;
    }
}