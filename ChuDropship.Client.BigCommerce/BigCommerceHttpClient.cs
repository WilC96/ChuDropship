using Microsoft.Extensions.Options;
using Serilog;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ChuDropship.Client.BigCommerce;

public interface IBigCommerceHttpClient
{
    ValueTask<T?> InvokeAsync<T>(HttpMethod httpMethod, string apiAction, CancellationToken cancellationToken, Dictionary<string, string>? queryStringData = null, object? postData = null, byte[]? fileData = null, string? accessTokenOverride = null) where T : class;

    ValueTask<bool> InvokeNoContentAsync(HttpMethod httpMethod, string apiAction, CancellationToken ct, Dictionary<string, string>? queryStringData = null, object? postData = null);
}

public sealed class BigCommerceHttpClient : IBigCommerceHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly StoreConfiguration _storeConfiguration;

    public BigCommerceHttpClient(
        HttpClient httpClient,
        IOptions<StoreConfiguration> configuration)
    {
        _httpClient = httpClient;
        _storeConfiguration = configuration.Value;
        _httpClient.DefaultRequestHeaders
            .Accept
            .Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async ValueTask<T?> InvokeAsync<T>(HttpMethod httpMethod, string apiAction, CancellationToken ct, Dictionary<string, string>? queryStringData = null, object? postData = null, byte[]? fileData = null, string? accessTokenOverride = null) where T : class
    {
        T? result = null;

        Validation();

        HttpRequestMessage request = new(httpMethod, apiAction);

        if (queryStringData != null && queryStringData.Count > 0)
        {
            var stringBuilder = new StringBuilder($"{apiAction}?");

            foreach (KeyValuePair<string, string> queryString in queryStringData)
            {
                stringBuilder.Append($"{queryString.Key}={queryString.Value}&");
            }

            var requestUri = stringBuilder.ToString().TrimEnd('&');
            request = new HttpRequestMessage(httpMethod, requestUri);
        }

        if (string.IsNullOrWhiteSpace(accessTokenOverride))
        {
            request.Headers.Add("x-auth-token", _storeConfiguration.AccessToken!);
        }
        else
        {
            request.Headers.Add("x-auth-token", accessTokenOverride);
        }

        if (postData != null)
        {
            var jsonFromPostData = JsonSerializer.Serialize(postData, new JsonSerializerOptions()
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            request.Content = new StringContent(jsonFromPostData, Encoding.UTF8, "application/json");

            request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        }

        if (fileData != null) // handle
        {
            using var form = new MultipartFormDataContent();
            using var fileContent = new ByteArrayContent(fileData);
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data");
            form.Add(fileContent, "BODY");

            request.Content = form;
        }

        HttpResponseMessage? apiResult = null;

        try
        {
            apiResult = await _httpClient.SendAsync(request, ct);

            if (apiResult.IsSuccessStatusCode)
            {
                string jsonStringFromResponse = await apiResult.Content.ReadAsStringAsync();

                if (!string.IsNullOrWhiteSpace(jsonStringFromResponse))
                {
                    result = JsonSerializer.Deserialize<T>(jsonStringFromResponse, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }
            else
            {
                Log.Warning($"An unsuccessful call was made to the BigCommerce API.{Environment.NewLine}{Environment.NewLine}URI: {apiAction}{Environment.NewLine}{Environment.NewLine}Method: {httpMethod}{Environment.NewLine}{Environment.NewLine}{apiResult.RequestMessage}{Environment.NewLine}{Environment.NewLine}{await apiResult.Content.ReadAsStringAsync()}");
            }
        }
        catch (JsonException ex)
        {
            Log.Error($"An error occurred deserializing call made to the BigCommerce API.{Environment.NewLine}{Environment.NewLine}URI: {apiAction}{Environment.NewLine}{Environment.NewLine}Method: {httpMethod}{Environment.NewLine}{Environment.NewLine}{ex.Message}{Environment.NewLine}{Environment.NewLine}{await apiResult?.Content.ReadAsStringAsync()!}");
        }
        catch (Exception ex)
        {
            Log.Error($"{ex}");
        }
        finally
        {
            apiResult?.Dispose();
        }

        return result;
    }

    public async ValueTask<bool> InvokeNoContentAsync(HttpMethod httpMethod, string apiAction, CancellationToken ct, Dictionary<string, string>? queryStringData = null, object? postData = null)
    {
        bool result = false;

        Validation();

        _httpClient.DefaultRequestHeaders
            .Accept
            .Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT header

        HttpRequestMessage request = new(httpMethod, apiAction);

        request.Headers.Add("x-auth-token", _storeConfiguration.AccessToken!);

        if (queryStringData != null && queryStringData.Count > 0)
        {
            var requestUri = $"{apiAction}?";

            foreach (KeyValuePair<string, string> queryString in queryStringData)
            {
                requestUri = $"{requestUri}{queryString.Key}={queryString.Value}&";
            }

            request = new HttpRequestMessage(httpMethod, requestUri[..^1]);
        }

        if (postData != null)
        {
            var jsonFromPostData = JsonSerializer.Serialize(postData, new JsonSerializerOptions()
            {
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            request.Content = new StringContent(jsonFromPostData, Encoding.UTF8, "application/json");
        }

        HttpResponseMessage? apiResult = null;

        try
        {
            apiResult = await _httpClient.SendAsync(request, ct);

            if (apiResult.IsSuccessStatusCode)
            {
                result = true;
            }
            else
            {
                Log.Warning($"An unsuccessful No Response call was made to the BigCommerce API.{Environment.NewLine}{Environment.NewLine}{apiResult.RequestMessage}{Environment.NewLine}{Environment.NewLine}{apiResult.Content}");
            }
        }
        catch (Exception ex)
        {
            Log.Warning($"A call errored that was made to the BigCommerce API.{Environment.NewLine}{Environment.NewLine}{ex.Message}{Environment.NewLine}{Environment.NewLine}API Action: {apiAction}");
        }
        finally
        {
            apiResult?.Dispose();
        }

        return result;
    }

    private void Validation()
    {
        if (_storeConfiguration is null)
        {
            Log.Error($"{nameof(BigCommerceHttpClient)} - Configuration object is null.");
            throw new InvalidOperationException("Configuration object is null.");
        }

        if (string.IsNullOrWhiteSpace(_storeConfiguration.StoreHash))
        {
            Log.Error($"{nameof(BigCommerceHttpClient)} - StoreHash must not be null or empty for BC API call.");
            throw new ArgumentNullException("StoreHash must not be null or empty for BC API call.");
        }

        if (_storeConfiguration is null)
        {
            Log.Error($"{nameof(BigCommerceHttpClient)} - No store configuration data for Store Hash");
            throw new NullReferenceException("No store configuration data for Store Hash");
        }

        if (string.IsNullOrWhiteSpace(_storeConfiguration.BaseUri))
        {
            Log.Error($"{nameof(BigCommerceHttpClient)} - Base URI is not configured for store hash");
            throw new InvalidOperationException("Base URI is not configured for store hash");
        }

        if (string.IsNullOrWhiteSpace(_storeConfiguration.AccessToken))
        {
            Log.Error($"{nameof(BigCommerceHttpClient)} - AccessToken is not configured for store hash");
            throw new InvalidOperationException("AccessToken is not configured for store hash");
        }
    }
}
