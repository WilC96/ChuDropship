using Serilog;
using Shared.Model.InternalApi.Core;
using Shared.Model.InternalApi.Cygnus;

namespace ChuDropship.Client.Api.CygnusApi;

public interface IReadOnlyCygnusItemService
{
    ValueTask<CygnusItem?> GetCygnusItemByBarcodeAsync(string barcode, CancellationToken ct);

    ValueTask<CygnusItem?> GetCygnusItemBySkuAsync(string sku, CancellationToken ct);
}

public interface IWriteOnlyCygnusItemService
{

}

public sealed class CygnusItemService : IReadOnlyCygnusItemService, IWriteOnlyCygnusItemService
{
    private ICygnusOpenApiClient _client;

    public CygnusItemService(
        ICygnusOpenApiClient client)
    {
        _client = client;
    }

    public async ValueTask<CygnusItem?> GetCygnusItemByBarcodeAsync(string barcode, CancellationToken ct)
    {
        return await GetCygnusItemAsync("barcode", barcode, ct);
    }

    public async ValueTask<CygnusItem?> GetCygnusItemBySkuAsync(string sku, CancellationToken ct)
    {
        return await GetCygnusItemAsync("sku", sku, ct);
    }

    private async ValueTask<CygnusItem?> GetCygnusItemAsync(string key, string value, CancellationToken ct)
    {
        CygnusItem? result = null;

        var queryString = new Dictionary<string, string>
        {
            { key, value }
        };

        try
        {
            var response = await _client.InvokeAsync<ApiBaseResponse<CygnusItem>>(HttpMethod.Get, $"items/{key}", ct, queryString);

            if (response?.DataList?.Any() ?? false)
            {
                result = response.DataList.FirstOrDefault();
            }
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(GetCygnusItemAsync)} Errored. {ex.Message}");
        }

        return result;
    }
}
