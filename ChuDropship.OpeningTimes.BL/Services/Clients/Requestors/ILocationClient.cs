using Shared.Model.BigCommerce.OpeningTimes;
using Shared.Model.Core;

namespace ChuDropship.OpeningTimes.BL.Services.Clients.Requestors;

public interface ILocationClient
{
    ValueTask<List<Location>?> GetLocationsAsync
    (
        CancellationToken cancellationToken,
        bool? isActive = null,
        bool? isDefault = null,
        int? limit = null,
        IEnumerable<string>? locationCodes = null,
        IEnumerable<int>? locationIds = null,
        bool? managedByExternalSource = null,
        int? page = null,
        bool? storefrontVisibility = null,
        IEnumerable<string>? typeIds = null);

    ValueTask<TransactionResponse?> UpdateLocationAsync(
        Location location,
        CancellationToken cancellationToken);

    ValueTask<List<LocationMetafields>?> GetLocationMetafieldsAsync(
        int locationId,
        CancellationToken cancellationToken);

    ValueTask<LocationMetafields?> CreateLocationMetafieldAsync(
        int locationId,
        LocationMetafields locationMetafields,
        CancellationToken cancellationToken);

    ValueTask<TransactionResponse?> UpdateLocationMetafieldAsync(
        int locationId,
        int metafieldId,
        LocationMetafields locationMetafields,
        CancellationToken cancellationToken);

    ValueTask<bool> DeleteMetafieldsByLocationIdAsync(
        int locationId,
        int metafieldId,
        CancellationToken cancellationToken);
}
