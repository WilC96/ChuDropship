using ChuDropship.SqlDataAccess.Ism;
using Shared.Model.SSMS.ISM;

namespace ChuDropship.ISM.BL.Services;

public interface IReadOnlyIsmAzureRepo
{
    ValueTask<List<BranchStockMovementHeaderDto>?> HeaderGetListAsync(
        CancellationToken ct,
        int? id = null,
        string? siteFrom = null,
        string? siteFromLabel = null,
        string? siteTo = null,
        string? siteToLabel = null,
        IsmHeaderStatus? statusId = null,
        int? totalUnits = null,
        decimal? totalValue = null,
        string? createdBy = null,
        DateTime? createdAfter = null,
        string? description = null);

    ValueTask<List<BranchStockMovementLineDto>?> LineGetListAsync(
        CancellationToken ct,
        int? id = null,
        int? branchStockMovementHeaderId = null,
        string? sku = null,
        string? createdBy = null);
}

public interface IWriteOnlyIsmAzureRepo
{
    ValueTask<BranchStockMovementHeaderDto?> HeaderUpsertAsync(
        CancellationToken ct,
        int? id = null,
        string? siteFrom = null,
        string? siteFromLabel = null,
        string? siteTo = null,
        string? siteToLabel = null,
        IsmHeaderStatus? statusId = null,
        int? totalUnits = null,
        decimal? totalValue = null,
        string? createdBy = null,
        string? description = null,
        bool? isSubmitting = null);

    ValueTask<BranchStockMovementLineDto?> LineUpsertAsync(
        CancellationToken ct,
        int? id = null,
        int? branchStockMovementHeaderId = null,
        string? sku = null,
        decimal? price = null,
        int? qty = null,
        string? info = null,
        string? createdBy = null);

    ValueTask<bool> LineDeleteAsync(CancellationToken ct, int id);
}

public sealed class IsmAzureRepo : IReadOnlyIsmAzureRepo, IWriteOnlyIsmAzureRepo
{
    private readonly IIsmAzureSql _client;

    public IsmAzureRepo(IIsmAzureSql client)
    {
        _client = client;
    }

    public async ValueTask<List<BranchStockMovementHeaderDto>?> HeaderGetListAsync(
        CancellationToken ct,
        int? id = null,
        string? siteFrom = null,
        string? siteFromLabel = null,
        string? siteTo = null,
        string? siteToLabel = null,
        IsmHeaderStatus? statusId = null,
        int? totalUnits = null,
        decimal? totalValue = null,
        string? createdBy = null,
        DateTime? createdAfter = null,
        string? description = null)
    {
        List<BranchStockMovementHeaderDto>? result = null;

        var response = await _client.HeaderGetListAsync(ct, id, siteFrom, siteFromLabel, siteTo, siteToLabel, statusId, totalUnits, totalValue, createdBy, createdAfter, description);

        if (response is not null)
        {
            result = response.ToList();
        }

        return result;
    }

    public async ValueTask<BranchStockMovementHeaderDto?> HeaderUpsertAsync(
        CancellationToken ct,
        int? id = null,
        string? siteFrom = null,
        string? siteFromLabel = null,
        string? siteTo = null,
        string? siteToLabel = null,
        IsmHeaderStatus? statusId = null,
        int? totalUnits = null,
        decimal? totalValue = null,
        string? createdBy = null,
        string? description = null,
        bool? isSubmitting = null)
    {
        BranchStockMovementHeaderDto? result = null;

        var response = await _client.HeaderUpsertAsync(ct, id, siteFrom, siteFromLabel, siteTo, siteToLabel, statusId, totalUnits, totalValue, createdBy, description, isSubmitting);

        if (response is not null)
        {
            result = response;
        }

        return result;
    }

    public async ValueTask<List<BranchStockMovementLineDto>?> LineGetListAsync(
        CancellationToken ct,
        int? id = null,
        int? branchStockMovementHeaderId = null,
        string? sku = null,
        string? createdBy = null)
    {
        List<BranchStockMovementLineDto>? result = null;

        var response = await _client.LineGetListAsync(ct, id, branchStockMovementHeaderId, sku, createdBy);

        if (response is not null)
        {
            result = response.ToList();
        }

        return result;
    }

    public async ValueTask<BranchStockMovementLineDto?> LineUpsertAsync(
        CancellationToken ct,
        int? id = null,
        int? branchStockMovementHeaderId = null,
        string? sku = null,
        decimal? price = null,
        int? qty = null,
        string? info = null,
        string? createdBy = null)
    {
        BranchStockMovementLineDto? result = null;

        var response = await _client.LineUpsertAsync(ct, id, branchStockMovementHeaderId, sku, price, qty, info, createdBy);

        if (response is not null)
        {
            result = response;
        }

        return result;
    }

    public async ValueTask<bool> LineDeleteAsync(CancellationToken ct, int id)
    {
        return await _client.LineDeleteAsync(ct, id);
    }
}
