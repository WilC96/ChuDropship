using Serilog;
using Shared.Model.SSMS.StockAdjustments;

namespace ChuDropship.SqlDataAccess.StockAdjustments;

public interface IReadOnlyStockAdjustmentsRepo
{
    Task<List<StockAdjustmentHeaderDto>?> SelectStockAdjustmentsHeadersListAsync(
        CancellationToken ct,
        int? id = null,
        DateTime? postingDate = null,
        string? description = null,
        string? reference = null,
        StockAdjustmentsStatus? statusId = null,
        bool? isActive = null,
        StockAdjustmentsType? typeId = null,
        string? createdBy = null,
        DateTime? createdAfter = null);

    Task<List<StockAdjustmentLineDto>?> SelectStockAdjustmentsLinesListAsync(
        CancellationToken ct,
        int? id = null,
        int? headerId = null,
        int? qty = null,
        string? sku = null,
        string? locationCode = null,
        string? binCode = null,
        string? lineNote = null,
        string? createdBy = null,
        DateTime? createdAfter = null);
}

public interface IWriteOnlyStockAdjustmentsRepo
{
    Task<StockAdjustmentHeaderDto?> UpsertStockAdjustmentsHeaderAsync(
        CancellationToken ct,
        int? id = null,
        DateTime? postingDate = null,
        string? description = null,
        string? reference = null,
        StockAdjustmentsStatus? statusId = null,
        bool isActive = true,
        StockAdjustmentsType? typeId = null,
        bool? isTest = null,
        string? createdBy = null);

    Task<StockAdjustmentLineDto?> UpsertStockAdjustmentsLineAsync(
        CancellationToken ct,
        int? id = null,
        int? headerId = null,
        int? qty = null,
        string? sku = null,
        string? locationCode = null,
        string? binCode = null,
        string? lineNote = null,
        string? createdBy = null);

    Task<bool> DeleteStockAdjustmentsHeaderAndLinesAsync(
        CancellationToken ct,
        int? headerId = null);

    Task<bool> DeleteStockAdjustmentsLineAsync(
        CancellationToken ct,
        int? lineId = null);
}

public sealed class StockAdjustmentsAzureSql : IReadOnlyStockAdjustmentsRepo, IWriteOnlyStockAdjustmentsRepo
{
    private readonly IAzureSqlDataAccessClient? _client;

    public StockAdjustmentsAzureSql(
        IAzureSqlDataAccessClient? client)
    {
        _client = client;
    }

    public async Task<List<StockAdjustmentHeaderDto>?> SelectStockAdjustmentsHeadersListAsync(
        CancellationToken ct,
        int? id = null,
        DateTime? postingDate = null,
        string? description = null,
        string? reference = null,
        StockAdjustmentsStatus? statusId = null,
        bool? isActive = null,
        StockAdjustmentsType? typeId = null,

        string? createdBy = null,
        DateTime? createdAfter = null)
    {
        List<StockAdjustmentHeaderDto>? result = null;

        try
        {
            var statusIdInt = statusId.HasValue ? (int)statusId.Value : (int?)null;
            var typeIdInt = typeId.HasValue ? (int)typeId.Value : (int?)null;

            StockAdjustmentsReason? reasonId = null;
            var reasonIdInt = reasonId.HasValue ? (int)reasonId.Value : (int?)null;

            var selectParams = new
            {
                id,
                postingDate,
                description,
                reference,
                statusId = statusIdInt,
                isActive,
                typeId = typeIdInt,
                reasonId = reasonIdInt,
                createdBy,
                createdAfter
            };

            var response = _client is not null ?
                await _client.GetListAsync<StockAdjustmentHeaderDto>("[businesscentral].[Select_StockAdjustmentsHeader]", selectParams) : null;

            if (response?.Any() ?? false)
            {
                result = response.ToList();
            }
        }
        catch (Exception ex)
        {
            Log.Warning($"Error at {nameof(SelectStockAdjustmentsHeadersListAsync)}: {ex}");
        }

        return result;
    }

    public async Task<List<StockAdjustmentLineDto>?> SelectStockAdjustmentsLinesListAsync(
        CancellationToken ct,
        int? id = null,
        int? headerId = null,
        int? qty = null,
        string? sku = null,
        string? locationCode = null,
        string? binCode = null,
        string? lineNote = null,
        string? createdBy = null,
        DateTime? createdAfter = null)
    {
        List<StockAdjustmentLineDto>? result = null;

        try
        {
            var selectParams = new
            {
                id,
                headerId,
                qty,
                sku,
                locationCode,
                binCode,
                lineNote,
                createdBy,
                createdAfter
            };

            var response = _client is not null ?
                await _client.GetListAsync<StockAdjustmentLineDto>("[businesscentral].[Select_StockAdjustmentsLine]", selectParams) : null;

            if (response?.Any() ?? false)
            {
                result = response.ToList();
            }
        }
        catch (Exception ex)
        {
            Log.Warning($"Error at {nameof(SelectStockAdjustmentsLinesListAsync)}: {ex}");
        }

        return result;
    }

    public async Task<StockAdjustmentHeaderDto?> UpsertStockAdjustmentsHeaderAsync(
        CancellationToken ct,
        int? id = null,
        DateTime? postingDate = null,
        string? description = null,
        string? reference = null,
        StockAdjustmentsStatus? statusId = null,
        bool isActive = true,
        StockAdjustmentsType? typeId = null,
        bool? isTest = null,
        string? createdBy = null)
    {
        StockAdjustmentHeaderDto? result = null;

        try
        {
            var statusIdInt = statusId.HasValue ? (int)statusId.Value : (int?)null;
            var typeIdInt = typeId.HasValue ? (int)typeId.Value : (int?)null;

            StockAdjustmentsReason? reasonId = null;
            var reasonIdInt = reasonId.HasValue ? (int)reasonId.Value : (int?)null;

            if (!id.HasValue)
            {
                createdBy ??= "System";
            }

            var upsertParams = new
            {
                id,
                postingDate,
                description,
                reference,
                statusId = statusIdInt,
                isActive,
                typeId = typeIdInt,
                reasonId = reasonIdInt,
                isTest,
                createdBy
            };

            var response = _client is not null ?
                await _client.UpsertAsync<StockAdjustmentHeaderDto>("[businesscentral].[Upsert_StockAdjustmentsHeader]", upsertParams) : null;

            if (response is not null)
            {
                result = response;
            }
        }
        catch (Exception ex)
        {
            Log.Warning($"Error at {nameof(UpsertStockAdjustmentsHeaderAsync)}: {ex}");
        }

        return result;
    }

    public async Task<StockAdjustmentLineDto?> UpsertStockAdjustmentsLineAsync(
        CancellationToken ct,
        int? id = null,
        int? headerId = null,
        int? qty = null,
        string? sku = null,
        string? locationCode = null,
        string? binCode = null,
        string? lineNote = null,
        string? createdBy = null)
    {
        StockAdjustmentLineDto? result = null;

        try
        {
            var upsertParams = new
            {
                id,
                headerId,
                qty,
                sku,
                locationCode,
                binCode,
                lineNote,
                createdBy
            };

            var response = _client is not null ?
                await _client.UpsertAsync<StockAdjustmentLineDto>("[businesscentral].[Upsert_StockAdjustmentsLine]", upsertParams) : null;

            if (response is not null)
            {
                result = response;
            }
        }
        catch (Exception ex)
        {
            Log.Warning($"Error at {nameof(UpsertStockAdjustmentsLineAsync)}: {ex}");
        }

        return result;
    }

    public async Task<bool> DeleteStockAdjustmentsHeaderAndLinesAsync(
        CancellationToken ct,
        int? headerId = null)
    {
        if (!headerId.HasValue)
        {
            return false;
        }

        try
        {
            if (_client is null)
            {
                Log.Warning($"Error at {nameof(DeleteStockAdjustmentsHeaderAndLinesAsync)}: _client is null - Should never happen");
                return false;
            }

            var deleteParams = new
            {
                headerId
            };

            await _client.InvokeAsync("[businesscentral].[Delete_StockAdjustmentsHeaderAndLines]", deleteParams);

            return true;
        }
        catch (Exception ex)
        {
            Log.Warning($"Error at {nameof(DeleteStockAdjustmentsHeaderAndLinesAsync)}: {ex}");
            return false;
        }
    }

    public async Task<bool> DeleteStockAdjustmentsLineAsync(
        CancellationToken ct,
        int? lineId = null)
    {
        if (!lineId.HasValue)
        {
            return false;
        }

        try
        {
            if (_client is null)
            {
                Log.Warning($"Error at {nameof(DeleteStockAdjustmentsLineAsync)}: _client is null - Should never happen");
                return false;
            }

            var deleteParams = new
            {
                lineId
            };

            await _client.InvokeAsync("[businesscentral].[Delete_StockAdjustmentsLine]", deleteParams);

            return true;
        }
        catch (Exception ex)
        {
            Log.Warning($"Error at {nameof(DeleteStockAdjustmentsLineAsync)}: {ex}");
            return false;
        }
    }
}
