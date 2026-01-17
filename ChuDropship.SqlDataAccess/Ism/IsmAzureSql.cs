using Dapper;
using Shared.Model.SSMS.ISM;

namespace ChuDropship.SqlDataAccess.Ism;

public interface IIsmAzureSql
{
    ValueTask<IList<BranchStockMovementHeaderDto>?> HeaderGetListAsync(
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

    ValueTask<IList<BranchStockMovementLineDto>?> LineGetListAsync(
        CancellationToken ct,
        int? id = null,
        int? branchStockMovementHeaderId = null,
        string? sku = null,
        string? createdBy = null);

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

public sealed class IsmAzureSql : IIsmAzureSql
{
    private readonly IAzureSqlDataAccessClient _azureClient;

    public IsmAzureSql(IAzureSqlDataAccessClient client)
    {
        _azureClient = client;
    }

    public async ValueTask<IList<BranchStockMovementHeaderDto>?> HeaderGetListAsync(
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
        IList<BranchStockMovementHeaderDto>? result = null;        
        DynamicParameters parameters = new();
        if (id.HasValue) parameters.Add("@id", id);
        if (!string.IsNullOrEmpty(siteFrom)) parameters.Add("@siteFrom", siteFrom);
        if (!string.IsNullOrEmpty(siteFromLabel)) parameters.Add("@siteFromLabel", siteFromLabel);
        if (!string.IsNullOrEmpty(siteTo)) parameters.Add("@siteTo", siteTo);
        if (!string.IsNullOrEmpty(siteToLabel)) parameters.Add("@siteToLabel", siteToLabel);
        if (statusId.HasValue) parameters.Add("@statusId", statusId.Value);
        if (totalUnits.HasValue) parameters.Add("@totalUnits", totalUnits);
        if (totalValue.HasValue) parameters.Add("@totalValue", totalValue);
        if (!string.IsNullOrEmpty(createdBy)) parameters.Add("@createdBy", createdBy);
        if (createdAfter.HasValue) parameters.Add("@createdAfter", createdAfter);
        if (!string.IsNullOrEmpty(description)) parameters.Add("@description", description);

        if (ct.IsCancellationRequested) return result;

        if (_azureClient != null)
        {
            result = await _azureClient.GetListAsync<BranchStockMovementHeaderDto>("[ism].[Select_BranchStockMovementHeader]", parameters);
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

        DynamicParameters parameters = new();
        if (id.HasValue) parameters.Add("@id", id);
        if (!string.IsNullOrEmpty(siteFrom)) parameters.Add("@siteFrom", siteFrom);
        if (!string.IsNullOrEmpty(siteFromLabel)) parameters.Add("@siteFromLabel", siteFromLabel);
        if (!string.IsNullOrEmpty(siteTo)) parameters.Add("@siteTo", siteTo);
        if (!string.IsNullOrEmpty(siteToLabel)) parameters.Add("@siteToLabel", siteToLabel);
        if (statusId.HasValue) parameters.Add("@statusId", statusId.Value);
        if (totalUnits.HasValue) parameters.Add("@totalUnits", totalUnits);
        if (totalValue.HasValue) parameters.Add("@totalValue", totalValue);
        if (!string.IsNullOrEmpty(createdBy)) parameters.Add("@createdBy", createdBy);
        if (!string.IsNullOrEmpty(description)) parameters.Add("@description", description);
        if (isSubmitting.HasValue) parameters.Add("@isSubmitting", isSubmitting);

        if (ct.IsCancellationRequested) return result;

        if (_azureClient != null)
        {
            result = await _azureClient.UpsertAsync<BranchStockMovementHeaderDto>("[ism].[Upsert_BranchStockMovementHeader]", parameters);
        }

        return result;
    }

    public async ValueTask<IList<BranchStockMovementLineDto>?> LineGetListAsync(
        CancellationToken ct,
        int? id = null, 
        int? branchStockMovementHeaderId = null,
        string? sku = null,
        string? createdBy = null)
    {
        IList<BranchStockMovementLineDto>? result = null;
        DynamicParameters parameters = new();
        if (id.HasValue) parameters.Add("@id", id);
        if (branchStockMovementHeaderId.HasValue) parameters.Add("@branchStockMovementHeaderId", branchStockMovementHeaderId);
        if (!string.IsNullOrEmpty(sku)) parameters.Add("@sku", sku);
        if (!string.IsNullOrEmpty(createdBy)) parameters.Add("@createdBy", createdBy);

        if (ct.IsCancellationRequested) return result;

        if (_azureClient != null)
        {
            result = await _azureClient.GetListAsync<BranchStockMovementLineDto>("[ism].[Select_BranchStockMovementLine]", parameters);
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

        DynamicParameters parameters = new();
        if (id.HasValue) parameters.Add("@id", id);
        if (branchStockMovementHeaderId.HasValue) parameters.Add("@branchStockMovementHeaderId", branchStockMovementHeaderId);
        if (!string.IsNullOrEmpty(sku)) parameters.Add("@sku", sku);
        if (price.HasValue) parameters.Add("@price", price);
        if (qty.HasValue) parameters.Add("@qty", qty);
        if (!string.IsNullOrEmpty(info)) parameters.Add("@info", info);
        if (!string.IsNullOrEmpty(createdBy)) parameters.Add("@createdBy", createdBy);

        if (ct.IsCancellationRequested) return result;

        if (_azureClient != null)
        {
            result = await _azureClient.UpsertAsync<BranchStockMovementLineDto>("[ism].[Upsert_BranchStockMovementLine]", parameters);
        }

        return result;
    }

    public async ValueTask<bool> LineDeleteAsync(CancellationToken ct, int id)
    {
        bool result = false;

        DynamicParameters parameters = new();
        parameters.Add("@id", id);

        if (ct.IsCancellationRequested) return result;

        if (_azureClient != null)
        {
            result = await _azureClient.InvokeAsync("[ism].[Delete_BranchStockMovementLine]", parameters);
        }

        return result;
    }
}
