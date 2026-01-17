using ChuDropship.Client.BigCommerce;
using Shared.Model.BigCommerce.OpeningTimes;
using Shared.Model.Core;

namespace ChuDropship.OpeningTimes.BL.Services.Clients.Requestors;

public sealed class LocationClient : ILocationClient
{
    private readonly IBigCommerceHttpClient _bigCommerceClient;

    private readonly string apiActionBase = "v3/inventory/locations";

    public LocationClient(IBigCommerceHttpClient bigCommerceClient)
    {
        _bigCommerceClient = bigCommerceClient;
    }

    public async ValueTask<List<Location>?> GetLocationsAsync(
        CancellationToken cancellationToken,
        bool? isActive = null,
        bool? isDefault = null,
        int? limit = null,
        IEnumerable<string>? locationCodes = null,
        IEnumerable<int>? locationIds = null,
        bool? managedByExternalSource = null,
        int? page = null,
        bool? storefrontVisibility = null,
        IEnumerable<string>? typeIds = null)
    {
        if (cancellationToken.IsCancellationRequested) return null;

        Dictionary<string, string>? queries = new();

        if (isActive.HasValue) queries.Add("is_active", isActive.Value.ToString().ToLower());
        if (isDefault.HasValue) queries.Add("is_default", isDefault.Value.ToString().ToLower());
        if (limit.HasValue) queries.Add("limit", limit.Value + "");
        if (page.HasValue) queries.Add("page", page.Value + "");
        if (managedByExternalSource.HasValue) queries.Add("managed_by_external_source", managedByExternalSource.Value + "");
        if (storefrontVisibility.HasValue) queries.Add("storefront_visibility", storefrontVisibility.Value + "");

        if (locationCodes != null && locationCodes.Any()) queries.Add("location_code:in", string.Join(",", locationCodes));
        if (locationIds != null && locationIds.Any()) queries.Add("location_id:in", string.Join(",", locationIds));
        if (typeIds != null && typeIds.Any()) queries.Add("type_id:in", string.Join(",", typeIds));

        if (!queries.Any()) queries = null;

        ResponseList<Location>? bcResponse =
            await _bigCommerceClient.InvokeAsync<ResponseList<Location>>(
                HttpMethod.Get,
                apiActionBase,
                cancellationToken,
                queries);

        List<Location>? result = new();

        if (bcResponse != null && bcResponse.Data != null)
        {
            result = bcResponse.Data.ToList();
        }

        return result;
    }

    public async ValueTask<TransactionResponse?> UpdateLocationAsync(
            Location location,
            CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested || location is null)
        {
            return null;
        }

        var response =
            await _bigCommerceClient.InvokeAsync<TransactionResponse>(
                HttpMethod.Put,
                apiActionBase,
                cancellationToken,
                postData: new List<Location> { location });

        return response;
    }

    public async ValueTask<List<LocationMetafields>?> GetLocationMetafieldsAsync(
        int locationId,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested) return null;

        ResponseList<LocationMetafields>? bcResponse =
            await _bigCommerceClient.InvokeAsync<ResponseList<LocationMetafields>>(
                HttpMethod.Get,
                apiActionBase + $"/{locationId}/metafields",
                cancellationToken);

        List<LocationMetafields>? result = new();

        if (bcResponse != null && bcResponse.Data != null)
        {
            result = bcResponse.Data.ToList();
        }

        return result;
    }

    public async ValueTask<LocationMetafields?> CreateLocationMetafieldAsync(
        int locationId,
        LocationMetafields locationMetafields,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested || locationMetafields is null) return null;

        ResponseCreate<LocationMetafields>? bcResponse =
            await _bigCommerceClient.InvokeAsync<ResponseCreate<LocationMetafields>>(
                HttpMethod.Post,
                apiActionBase + $"/{locationId}/metafields",
                cancellationToken,
                postData: locationMetafields);

        LocationMetafields result = new();

        if (bcResponse != null && bcResponse.Data != null)
        {
            result = bcResponse.Data;
        }

        return result;
    }

    public async ValueTask<TransactionResponse?> UpdateLocationMetafieldAsync(
        int locationId,
        int metafieldId,
        LocationMetafields locationMetafields,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested || locationMetafields is null) return null;

        var response =
            await _bigCommerceClient.InvokeAsync<TransactionResponse>(
                HttpMethod.Put,
                apiActionBase + $"/{locationId}/metafields/{metafieldId}",
                cancellationToken,
                postData: locationMetafields);

        return response;
    }

    public async ValueTask<bool> DeleteMetafieldsByLocationIdAsync(
        int locationId,
        int metafieldId,
        CancellationToken cancellationToken)
    {
        bool result = false;

        if (_bigCommerceClient != null)
        {
            result = await _bigCommerceClient.InvokeNoContentAsync(
                HttpMethod.Delete,
                apiActionBase + $"/{locationId}/metafields/{metafieldId}",
                cancellationToken);
        }

        return result;
    }
}
