using Serilog;
using System.Net.Http.Headers;
using System.Text.Json;

namespace ChuDropship.Client.Api;

public interface IBusinessCentralApiClient
{
    ValueTask<T?> InvokeAsync<T>(
        HttpMethod httpMethod,
        string apiAction,
        CancellationToken ct,
        Dictionary<string, string>? queryStringData = null,
        object? postData = null);

    ValueTask<bool> InvokeNoContentAsync(
        HttpMethod httpMethod,
        string apiAction,
        CancellationToken ct,
        Dictionary<string, string>? queryStringData = null,
        object? postData = null);
}

internal class BusinessCentralApiClient : GenericHttpClient, IBusinessCentralApiClient
{
    private readonly HttpClient _httpClient;

    public BusinessCentralApiClient(HttpClient client)
    {
        _httpClient = client;

        _httpClient.DefaultRequestHeaders
            .Accept
            .Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    protected override async ValueTask<bool> HandleNoContentResponse(HttpRequestMessage request, CancellationToken ct)
    {
        bool result = false;

        try
        {
            HttpResponseMessage response = await _httpClient!.SendAsync(request, ct);

            string jsonStringFromResponse2 = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                result = true;
            }
            else
            {
                string errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Request failed with status code {(int)response.StatusCode} - {response.ReasonPhrase}");
            }
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(HandleNoContentResponse)} exception: {ex.Message}");
            throw;
        }

        return result;
    }

    protected override async ValueTask<T?> HandleResponse<T>(HttpRequestMessage request, CancellationToken ct) where T : default
    {
        try
        {
            HttpResponseMessage response = await _httpClient!.SendAsync(request, ct);

            string jsonStringFromResponse2 = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var headers = response.Headers;
                string jsonStringFromResponse = await response.Content.ReadAsStringAsync();

                if (!string.IsNullOrWhiteSpace(jsonStringFromResponse))
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                    };

                    return JsonSerializer.Deserialize<T>(jsonStringFromResponse, options);
                }
            }
            else
            {
                string errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Request failed with status code {(int)response.StatusCode} - {response.ReasonPhrase}");
            }
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(HandleResponse)} exception: {ex.Message}");
            throw;
        }

        return default;
    }
}
