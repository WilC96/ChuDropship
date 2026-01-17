using Microsoft.Extensions.Options;
using Serilog;
using Shared.Model.SSMS;
using Shared.Model.SSMS.Notifications;
using Shared.Model.SSMS.StockEnquiry;
using System.Data.SqlClient;
using System.Data;
using Dapper;
using Shared.Model.SSMS.Historical;
using System.Text.Json;

namespace ChuDropship.SqlDataAccess;

public interface IIntranetSqlDataAccessClient
{
    ValueTask<bool> InvokeAsync(string sql, object? dataObject, bool goodsInUsingAzure = false);

    ValueTask<IList<T>> GetListAsync<T>(string sql, object? param, bool goodsInUsingAzure = false);

    ValueTask<string?> GetSkuByBarcodeAsync(string barcode, CancellationToken ct);

    ValueTask<List<StockEnquiryAuditDto>> GetStockEnquirySearchAuditAsync(CancellationToken ct);

    ValueTask<bool> PostSearchEnquiryAuditDataAsync(string searchTerm, int resultsCount, long loadTime, string createdBy, CancellationToken ct);

    ValueTask<List<GetRetailNotificationsDto>> GetRetailNotificationsAsync(CancellationToken ct);

    // Historical
    ValueTask<bool> TrackUserInteractionAsync(string buttonClicked, string createdBy, CancellationToken ct);

    // Most clicked buttons by branch
    ValueTask<List<ClicksByBranchDto>> GetClicksByBranchAsync(string storeName, CancellationToken ct);

    // Update opening times table
    ValueTask<bool> SpShopOpeningTimesUpdateAsync(string branchCode, string day, string opening, string closing, CancellationToken ct);
}

public class IntranetSqlDataAccessClient : IIntranetSqlDataAccessClient
{
    private RetailBlConfiguration? _storeConfiguration;

    private readonly SemaphoreSlim _singleLockTrackUserInteraction = new(1);
    private readonly SemaphoreSlim _singleLockUpdateOpeningTimes = new(1);

    public IntranetSqlDataAccessClient(
        IOptionsMonitor<RetailBlConfiguration> configuration)
    {
        if (configuration != null)
        {
            configuration.OnChange(e => _storeConfiguration = e);

            _storeConfiguration = configuration.CurrentValue;
        }
    }

    public async ValueTask<bool> InvokeAsync(string sql, object? dataObject, bool goodsInUsingAzure = false)
    {
        try
        {
            string? connectionString = goodsInUsingAzure ? _storeConfiguration?.AzureSqlConnectionString : _storeConfiguration?.IntranetConnectionString;

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is null or empty.");
            }

            using IDbConnection conn = new SqlConnection(connectionString);

            int rowsAffected = await conn.QueryFirstOrDefaultAsync<int>(sql, param: dataObject, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }
        catch (Exception e)
        {
            Log.Error("Dapper Invoke Errored", e);
            return false;
        }
    }

    public async ValueTask<IList<T>> GetListAsync<T>(string sql, object? param, bool goodsInUsingAzure = false)
    {
        List<T> result = new();

        try
        {
            string? connectionString = goodsInUsingAzure ? _storeConfiguration?.AzureSqlConnectionString : _storeConfiguration?.IntranetConnectionString;

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is null or empty.");
            }

            using IDbConnection conn = new SqlConnection(connectionString);

            IEnumerable<T> dbResult =
                await conn.QueryAsync<T>(sql, param: param, commandType: CommandType.StoredProcedure);

            if (dbResult.Any()) result.AddRange(dbResult);
        }
        catch (Exception e)
        {
            Log.Error("Dapper Get List Errored", e);
        }

        return result;
    }

    public async ValueTask<string?> GetSkuByBarcodeAsync(string barcode, CancellationToken ct)
    {
        try
        {
            string? connectionString = _storeConfiguration?.IntranetConnectionString;

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is null or empty.");
            }

            using SqlConnection conn = new(connectionString);

            await conn.OpenAsync(ct);

            var parameters = new { Barcode = barcode };

            var result = await conn.QueryFirstOrDefaultAsync<StockEnquiryBarcodeSkuMapperGetSkuByBarcodeDto>(
                "spStockEnquiry_BarcodeSkuMapper_GetSkuByBarcode",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result?.Sku;
        }
        catch (SqlException ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Sql exception from method {nameof(GetSkuByBarcodeAsync)}: {ex}");
            return string.Empty;
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Exception from method {nameof(GetSkuByBarcodeAsync)}: {ex}");
            return string.Empty;
        }
    }

    public async ValueTask<List<StockEnquiryAuditDto>> GetStockEnquirySearchAuditAsync(CancellationToken ct)
    {
        try
        {
            string? connectionString = _storeConfiguration?.IntranetConnectionString;

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is null or empty.");
            }

            using SqlConnection conn = new(connectionString);

            await conn.OpenAsync(ct);

            var result = await conn.QueryAsync<StockEnquiryAuditDto>(
                "stockenquiry.spAuditSelect",
                commandType: CommandType.StoredProcedure);

            return result.ToList();
        }
        catch (SqlException ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Sql exception from method {nameof(GetStockEnquirySearchAuditAsync)}: {ex}");
            return new List<StockEnquiryAuditDto>();
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Exception from method {nameof(GetStockEnquirySearchAuditAsync)}: {ex}");
            return new List<StockEnquiryAuditDto>();
        }
    }

    public async ValueTask<bool> PostSearchEnquiryAuditDataAsync(string searchTerm, int resultsCount, long loadTime, string createdBy, CancellationToken ct)
    {
        try
        {
            string? connectionString = _storeConfiguration?.IntranetConnectionString;

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is null or empty.");
            }

            using SqlConnection conn = new(connectionString);

            await conn.OpenAsync(ct);

            var parameters = new
            {
                searchTerm,
                resultsCount,
                loadTime,
                createdBy
            };

            int executeResponse = await conn.ExecuteAsync(
                "stockenquiry.spAuditInsert",
                parameters,
                commandType: CommandType.StoredProcedure);

            return executeResponse == -1;
        }
        catch (SqlException ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Sql exception from method {nameof(PostSearchEnquiryAuditDataAsync)}: {ex}");
            return false;
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Exception from method {nameof(PostSearchEnquiryAuditDataAsync)}: {ex}");
            return false;
        }
    }

    public async ValueTask<List<GetRetailNotificationsDto>> GetRetailNotificationsAsync(CancellationToken ct)
    {
        try
        {
            string? connectionString = _storeConfiguration?.IntranetConnectionString;

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is null or empty.");
            }

            using SqlConnection conn = new(connectionString);

            await conn.OpenAsync(ct);

            var result = await conn.QueryAsync<GetRetailNotificationsDto>(
                "spGetRetailNotifications",
                commandType: CommandType.StoredProcedure);

            return result.ToList();
        }
        catch (SqlException ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Sql exception from method {nameof(GetRetailNotificationsAsync)}: {ex}");
            return new List<GetRetailNotificationsDto>();
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Exception from method {nameof(GetRetailNotificationsAsync)}: {ex}");
            return new List<GetRetailNotificationsDto>();
        }
    }

    // PostUserButtonClick("TimesheetEntryButtonClick", DateTime.UtcNow, GetUserIp(CurrentHttpContext));
    public async ValueTask<bool> TrackUserInteractionAsync(string buttonClicked, string createdBy, CancellationToken ct)
    {
        await _singleLockTrackUserInteraction.WaitAsync(ct);

        try
        {
            string? connectionString = _storeConfiguration?.IntranetConnectionString;

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is null or empty.");
            }

            using SqlConnection conn = new(connectionString);

            await conn.OpenAsync(ct);

            var parameters = new
            {
                createdBy,
                buttonClicked
            };

            int executeResponse = await conn.ExecuteAsync(
                "dbo.spRetailPortal_HistoricalInsert", //spRetailPortal_HistoricalInsert spRetailPortal_UserButtonTrackerInsert
                parameters,
                commandType: CommandType.StoredProcedure);

            return executeResponse == 1;
        }
        catch (SqlException ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Sql exception from method {nameof(TrackUserInteractionAsync)}: {ex}");
            return false;
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Exception from method {nameof(TrackUserInteractionAsync)}: {ex}");
            return false;
        }
        finally
        {
            _singleLockTrackUserInteraction.Release();
        }
    }

    public async ValueTask<List<ClicksByBranchDto>> GetClicksByBranchAsync(string storeName, CancellationToken ct)
    {
        try
        {
            string? connectionString = _storeConfiguration?.IntranetConnectionString;

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is null or empty.");
            }

            using SqlConnection conn = new(connectionString);

            await conn.OpenAsync(ct);

            var parameters = new
            {
                storeName
            };

            var result = await conn.QueryAsync<ClicksByBranchDto>(
                "dbo.spRetailPortal_HistoricalClicksByBranch", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 3);

            if (result is not null)
            {
                return result.ToList();
            }
            else
            {
                return new();
            }
        }
        catch (SqlException ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Sql exception from method {nameof(GetClicksByBranchAsync)}: {ex}");
            return new List<ClicksByBranchDto>();
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Exception from method {nameof(GetClicksByBranchAsync)}: {ex}");
            return new List<ClicksByBranchDto>();
        }
    }

    public async ValueTask<bool> SpShopOpeningTimesUpdateAsync(string branchCode, string day, string opening, string closing, CancellationToken ct)
    {
        await _singleLockUpdateOpeningTimes.WaitAsync(ct);

        try
        {
            string? connectionString = _storeConfiguration?.IntranetConnectionString;

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string is null or empty.");
            }

            using SqlConnection conn = new(connectionString);

            await conn.OpenAsync(ct);

            var parameters = new
            {
                branchCode,
                day,
                opening,
                closing,
            };

            int executeResponse = await conn.ExecuteAsync(
                "dbo.spShopOpeningTimes_Update",
                parameters,
                commandType: CommandType.StoredProcedure);

            return executeResponse == 1;
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(IntranetSqlDataAccessClient)}) Sql exception from method {nameof(SpShopOpeningTimesUpdateAsync)}: {ex}");
            return false;
        }
        finally
        {
            _singleLockUpdateOpeningTimes.Release();
        }
    }
}
