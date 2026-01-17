using System.Text;
using Microsoft.Extensions.Options;
using System.Text.Json;
using ChuDropship.GoodsIn.Entities.Deliveries;
using ChuDropship.GoodsIn.Entities.Interlink;
using Shared.Model.Interlink.CustomerHistory;
using Shared.Model.SSMS;
using Serilog;
using Shared.Model.Interlink.Direct;
using Shared.Model.Interlink;

namespace ChuDropship.Client.Interlink;

public interface IInterlinkClient
{
    /// <summary>
    ///     Build the payload to send to interlink
    /// </summary>
    /// <param name="header"></param>
    /// <param name="lines"></param>
    /// <param name="cancellationToken">A way to stop the function early</param>
    /// <returns></returns>
    //Confirmation? MapData(ConfirmationSummaryDTO confirmationSummary, CancellationToken ct);

    //Task<bool> SendDataToInterlink(Confirmation? data, CancellationToken ct);

    // Customer History
    ValueTask<CustomerDetailsResponse?> CustomerSearchAsync(string paramPostCode, string paramSurname, string paramCustNumber, string paramExact, CancellationToken ct);

    ValueTask<CustomerOrdersResponse?> GetCustomerOrdersAsync(string paramCustNumber, CancellationToken ct);

    // Direct Orders
    ValueTask<DirectCustomerOrderDetailResponse?> GetCustomerDirectOrdersAsync(string orderRef, CancellationToken ct);

    ValueTask<List<DirectCustomerOrderSearchResponse>> SearchCustomerDirectOrdersAsync(
       CancellationToken ct,
       Int32? customerNumber = null,
       String? orderRef = null,
       DateTime? startDate = null,
       DateTime? endDate = null,
       String? orderType = null,
       String? orderStatus = null,
       String? lotRef = null,
       String? pcode = null,
       Int32 resultLimit = 200);

    Task<bool> Ping(CancellationToken ct);
}

public sealed class InterlinkClient : IInterlinkClient
{
    private readonly HttpClient _httpClient;
    private RetailBlConfiguration? _configuration;

    public InterlinkClient(
        HttpClient httpClient,
        IOptionsMonitor<RetailBlConfiguration>? configuration)
    {
        _httpClient = httpClient;

        if (configuration != null)
        {
            configuration.OnChange(e => _configuration = e);

            _configuration = configuration.CurrentValue;
        }
    }

    //public Confirmation? MapData(ConfirmationSummaryDTO confirmationSummary, CancellationToken ct)
    //{
    //    if (ct.IsCancellationRequested) return null;

    //    Confirmation result = new();
    //    result.Id = confirmationSummary.Header!.Id;
    //    result.DateTimeReceived = DateTime.Now;
    //    result.GoodsReceivedNote = confirmationSummary.Header.DespatchRef;
    //    result.PickingRef = confirmationSummary.Header.PickNumber;
    //    result.From = confirmationSummary.Header.Who;
    //    result.Site = confirmationSummary.Header.Site; // ?? - Should this be the confirming site

    //    List<ConfirmationLine> confirmedLines = new();

    //    if (!confirmationSummary.Lines!.Any()) return result;

    //    foreach (DespatchLineDto dtoLine in confirmationSummary.Lines!)
    //    {
    //        if (ct.IsCancellationRequested) break;
    //        if (dtoLine == null) continue;

    //        ConfirmationLine line = new();
    //        line.Id = dtoLine.DespatchLine!.Id!.Value;
    //        line.ProductId = dtoLine.Product!.SKU;
    //        line.QtyDelivered = dtoLine.DespatchLine.QtyDelivered;
    //        line.QtyConfirmed = dtoLine?.DespatchLine?.QtyConfirmed ?? 0;
    //        line.ProductDescription = dtoLine!.Product.ProductName;
    //        line.PickLineId = dtoLine!.DespatchLine?.PickLineId;

    //        confirmedLines.Add(line);
    //    }

    //    result.Lines = confirmedLines;

    //    return result;
    //}

    //public async Task<bool> SendDataToInterlink(Confirmation? data, CancellationToken ct)
    //{
    //    if (data == null || ct.IsCancellationRequested || _configuration!.TestMode) return false;

    //    StringContent dataJson = new(Newtonsoft.Json.JsonConvert.SerializeObject(data), Encoding.UTF8);

    //    HttpResponseMessage response = await _httpClient.PostAsync("BranchDespatchReply", dataJson);

    //    return response.IsSuccessStatusCode;
    //}

    public async ValueTask<CustomerDetailsResponse?> CustomerSearchAsync(string paramPostCode, string paramSurname, string paramCustNumber, string paramExact, CancellationToken ct)
    {
        if (ct.IsCancellationRequested) return new CustomerDetailsResponse();

        string requestUrl = $"CustomerDetails?ipRequest={paramPostCode}|{paramSurname}|{paramCustNumber}|{paramExact}";

        CustomerDetailsResponse? result = null;

        HttpResponseMessage? response = null;

        try
        {
            response = await _httpClient.GetAsync(requestUrl, ct);

            if (response.IsSuccessStatusCode)
            {
                string jsonStringFromResponse = await response.Content.ReadAsStringAsync(ct);

                if (!string.IsNullOrWhiteSpace(jsonStringFromResponse))
                {
                    var jsonObject = JsonSerializer.Deserialize<JsonElement>(jsonStringFromResponse);

                    if (jsonObject.TryGetProperty("CustomerDetailsResponse", out var customerResponseProperty))
                    {
                        var ttOutputProperty = customerResponseProperty.GetProperty("ttOutput");

                        if (ttOutputProperty.TryGetProperty("ttOutputRow", out var ttOutputRowProperty))
                        {
                            if (ttOutputRowProperty.ValueKind == JsonValueKind.Array)
                            {
                                // JSON represents an array of customers
                                result = new CustomerDetailsResponse
                                {
                                    CustomerDetailsResponseFirstChild = new CustomerDetailsResponseFirstChild
                                    {
                                        CustomerDetailsResponseSecondChild = new CustomerDetailsResponseSecondChild
                                        {
                                            ManyCustomers = JsonSerializer.Deserialize<List<CustomerDetail>>(ttOutputRowProperty.GetRawText())
                                        }
                                    }
                                };
                            }
                            else if (ttOutputRowProperty.ValueKind == JsonValueKind.Object)
                            {
                                // JSON represents a single customer
                                result = new CustomerDetailsResponse
                                {
                                    CustomerDetailsResponseFirstChild = new CustomerDetailsResponseFirstChild
                                    {
                                        CustomerDetailsResponseSecondChild = new CustomerDetailsResponseSecondChild
                                        {
                                            SingleCustomer = JsonSerializer.Deserialize<CustomerDetail>(ttOutputRowProperty.GetRawText())
                                        }
                                    }
                                };
                            }
                        }
                    }
                }
            }
            else
            {
                Log.Error($"Customer History interlink call via {nameof(CustomerSearchAsync)} unsuccessful. Status Code: {response.StatusCode}");
            }
        }
        catch (JsonException ex)
        {
            Log.Information($"Customer History - Handled JsonException: {ex}");
        }
        catch (Exception ex)
        {
            //should I use TruncateStringInclWholeWord? - json too large
            //Log.Information($"Customer History - Handled Exception: {ex}. Json: {jsonStringFromResponse}");

            Log.Information($"Customer History - Handled Exception. Request Url (paramPostCode | paramSurname | paramCustNumber | paramExact): {requestUrl}. Error: {ex}");
        }
        finally
        {
            response?.Dispose();
        }

        return result;
    }

    public async ValueTask<CustomerOrdersResponse?> GetCustomerOrdersAsync(string paramCustNumber, CancellationToken ct)
    {
        if (ct.IsCancellationRequested) return new CustomerOrdersResponse();

        string requestUrl = $"CustomerOrders?ipRequest={paramCustNumber}";

        CustomerOrdersResponse? result = null;

        HttpResponseMessage? response = null;

        try
        {
            response = await _httpClient.GetAsync(requestUrl, ct);

            if (response.IsSuccessStatusCode)
            {
                string jsonStringFromResponse = await response.Content.ReadAsStringAsync(ct);

                if (!string.IsNullOrWhiteSpace(jsonStringFromResponse))
                {
                    result = JsonSerializer.Deserialize<CustomerOrdersResponse>(jsonStringFromResponse, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
            }
            else
            {
                Log.Error($"Customer History interlink call via {nameof(CustomerSearchAsync)} unsuccessful. Status Code: {response.StatusCode}");
            }
        }
        catch (JsonException ex)
        {
            Log.Information($"Handled customer history response deserialization: {ex}");
        }
        catch (Exception ex)
        {
            Log.Error($"{ex}");
        }
        finally
        {
            response?.Dispose();
        }

        return result;
    }

    public async ValueTask<List<DirectCustomerOrderSearchResponse>> SearchCustomerDirectOrdersAsync(
        CancellationToken ct,
        Int32? customerNumber = null, 
        String? orderRef = null, 
        DateTime? startDate = null, 
        DateTime? endDate = null, 
        String? orderType = null, 
        String? orderStatus = null, 
        String? lotRef = null, 
        String? pcode = null, 
        Int32 resultLimit = 200)
    {
        if (ct.IsCancellationRequested) return new();

        string requestUrl = "options/order/list";

        Dictionary<String, String> searchParameters = new();

        if (customerNumber != null) searchParameters.Add("custnum", customerNumber.Value.ToString());

        if (!String.IsNullOrWhiteSpace(orderRef)) searchParameters.Add("orderref", orderRef);

        if (startDate != null) searchParameters.Add("startdate", startDate.Value.ToString("yyyy-MM-dd"));

        if (endDate != null) searchParameters.Add("enddate", endDate.Value.ToString("yyyy-MM-dd"));

        if (!String.IsNullOrWhiteSpace(orderType)) searchParameters.Add("ordertype", orderType);

        if (!String.IsNullOrWhiteSpace(orderStatus)) searchParameters.Add("orderstatus", orderStatus);

        if (!String.IsNullOrWhiteSpace(lotRef)) searchParameters.Add("lotref", lotRef);

        if (!String.IsNullOrWhiteSpace(pcode)) searchParameters.Add("pcode", pcode);

        searchParameters.Add("resultLimit", resultLimit.ToString());

        if (searchParameters != null && searchParameters.Count > 0)
        {
            var stringBuilder = new StringBuilder("?");

            foreach (KeyValuePair<string, string> queryString in searchParameters)
            {
                stringBuilder.Append($"{queryString.Key}={queryString.Value}&");
            }

            requestUrl += stringBuilder.ToString().TrimEnd('&');
        }

        List<DirectCustomerOrderSearchResponse> result = new();

        HttpResponseMessage? response = null;

        try
        {
            response = await _httpClient.GetAsync(requestUrl, ct);

            if (response.IsSuccessStatusCode)
            {
                string jsonStringFromResponse = await response.Content.ReadAsStringAsync(ct);

                if (!string.IsNullOrWhiteSpace(jsonStringFromResponse))
                {
                    var deserializedResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<InterlinkResponse<List<DirectCustomerOrderSearchResponse>>>(jsonStringFromResponse);

                    if (deserializedResponse is not null && deserializedResponse.Data is not null && deserializedResponse.Data.Any())
                    {
                        result = deserializedResponse.Data;
                    }
                }
            }
            else
            {
                Log.Error($"Customer Direct Order details interlink call via {nameof(GetCustomerDirectOrdersAsync)} unsuccessful. Status Code: {response.StatusCode}");
            }
        }
        catch (JsonException ex)
        {
            Log.Error($"Error deserializing customer directs order search list response: {ex}");
        }
        catch (Exception ex)
        {
            Log.Error($"{ex}");
        }
        finally
        {
            response?.Dispose();
        }

        return result;
    }

    public async ValueTask<DirectCustomerOrderDetailResponse?> GetCustomerDirectOrdersAsync(string orderRef, CancellationToken ct)
    {
        if (ct.IsCancellationRequested) return null;

        //orderRef = "108491";//108481//306963 order ref is receipt number
        //orderRef = "108494"; // multiple products and lines

        string requestUrl = $"options/order/detail?orderref={orderRef}";

        DirectCustomerOrderDetailResponse? result = null;

        HttpResponseMessage? response = null;

        try
        {
            //HttpClient httpClient = new();
            //httpClient.BaseAddress = new Uri("http://interlink:8590/");
            //httpClient.Timeout = TimeSpan.FromSeconds(120);

            //response = await httpClient.GetAsync(requestUrl, ct);

            response = await _httpClient.GetAsync(requestUrl, ct);

            if (response.IsSuccessStatusCode)
            {
                string jsonStringFromResponse = await response.Content.ReadAsStringAsync(ct);

                if (!string.IsNullOrWhiteSpace(jsonStringFromResponse))
                {
                    var deserializedResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<InterlinkResponse<DirectCustomerOrderDetailResponse>>(jsonStringFromResponse);

                    result = deserializedResponse?.Data;
                }
            }
            else
            {
                Log.Error($"Customer Direct Order details interlink call via {nameof(GetCustomerDirectOrdersAsync)} unsuccessful. Status Code: {response.StatusCode}");
            }
        }
        catch (JsonException ex)
        {
            Log.Error($"Error deserializing customer direct order search response: {ex}");
        }
        catch (Exception ex)
        {
            Log.Error($"{ex}");
        }
        finally
        {
            response?.Dispose();
        }

        return result;
    }

    public async Task<bool> Ping(CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested) return false;

        var response = await _httpClient.GetAsync("Ping?WSDL", cancellationToken);

        return response.IsSuccessStatusCode;
    }
}