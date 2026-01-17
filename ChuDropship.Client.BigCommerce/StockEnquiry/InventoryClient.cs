using Shared.Model.BigCommerce.StockEnquiry;
using Shared.Model.Core;

namespace ChuDropship.Client.BigCommerce.StockEnquiry;

public interface IInventoryClient
{
    ValueTask<List<InventoryResponse>?> GetInventoryAtLocationAsync(
        CancellationToken cancellationToken,
        int locationId,
        List<int>? variantIds = null,
        List<int>? productIds = null,
        List<string>? skus = null,
        int? page = null,
        int? limit = null);
}

public sealed class InventoryClient : IInventoryClient
{
    private readonly IBigCommerceHttpClient _bigCommerceHttpClient;

    private readonly string apiActionBase = "v3/inventory/locations";

    public InventoryClient(
        IBigCommerceHttpClient bigCommerceHttpClient)
    {
        _bigCommerceHttpClient = bigCommerceHttpClient;
    }

    public async ValueTask<List<InventoryResponse>?> GetInventoryAtLocationAsync(
        CancellationToken cancellationToken,
        int locationId, 
        List<int>? variantIds = null, 
        List<int>? productIds = null, 
        List<string>? skus = null, 
        int? page = null, 
        int? limit = null)
    {
        if (cancellationToken.IsCancellationRequested) return null;

        Dictionary<string, string>? queries = new();

        if (limit.HasValue) queries.Add("limit", limit.Value + "");
        if (page.HasValue) queries.Add("page", page.Value + "");
        if (variantIds != null && variantIds.Any()) queries.Add("variant_id:in", string.Join(",", variantIds));
        if (productIds != null && productIds.Any()) queries.Add("product_id:in", string.Join(",", productIds));
        if (skus != null && skus.Any()) queries.Add("sku:in", string.Join(",", skus));

        ResponseList<InventoryResponse>? bcResponse =
            await _bigCommerceHttpClient.InvokeAsync<ResponseList<InventoryResponse>>(
                HttpMethod.Get,
                apiActionBase + $"/{locationId}/items",
                cancellationToken,
                queries);

        List<InventoryResponse>? result = new();

        if (bcResponse != null && bcResponse.Data != null)
        {
            result = bcResponse.Data.ToList();
        }

        return result;
    }
}
