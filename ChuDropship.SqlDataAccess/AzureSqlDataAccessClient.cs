using Dapper;
using Microsoft.Extensions.Options;
using Serilog;
using Shared.Model.SSMS;
using Shared.Model.SSMS.Direct;
using System.Data;
using System.Data.SqlClient;

namespace ChuDropship.SqlDataAccess;

public interface IAzureSqlDataAccessClient
{
    ValueTask<IList<T>> GetListAsync<T>(string sql, object? param);

    ValueTask<T?> UpsertAsync<T>(string sql, object? dataObject);

    ValueTask<bool> InvokeAsync(string sql, object? dataObject);

    ValueTask InvokeNoContentAsync(string sql, object? dataObject);

    ValueTask<List<EposCustomerOrdersDto>> SelectEposCustomerOrdersAsync(
        CancellationToken ct,
        int? id = null,
        bool? processed = null,
        bool? active = null,
        bool? errored = null,
        string? receiptNumber = null,
        string? customerNumber = null,
        string? customerName = null,
        string? status = null,
        string? createdBy = null,
        DateTime? startDate = null);

    ValueTask<EposCustomerOrdersDto> UpsertEposCustomerOrdersAsync(
        string username,
        CancellationToken ct,
        int? id = null,
        bool? processed = null,
        bool? active = null,
        bool? errored = null,
        string? receiptNumber = null,
        string? customerNumber = null,
        string? customerName = null,
        string? status = null,
        string? customerOrder = null,
        string? productSnapshot = null);

    ValueTask<bool> DeleteEposCustomerOrdersAsync(int id, CancellationToken ct);

    ValueTask<List<EposCustomerOrdersHistoricalDto>> SelectEposCustomerOrdersHistoricalAsync(CancellationToken ct);
}

public class AzureSqlDataAccessClient : IAzureSqlDataAccessClient
{
    private volatile RetailBlConfiguration? _dbConfiguration;

    public AzureSqlDataAccessClient(
        IOptionsMonitor<RetailBlConfiguration> configuration)
    {
        if (configuration != null)
        {
            _dbConfiguration = configuration.CurrentValue;
            configuration.OnChange(newConfig =>
            {
                if (newConfig != null)
                {
                    Interlocked.Exchange(ref _dbConfiguration, newConfig);
                }
            });
        }
    }

    public async ValueTask<IList<T>> GetListAsync<T>(string sql, object? param)
    {
        List<T> result = new();

        if (_dbConfiguration == null) throw new ConfigurationException("Configuration is null. Azure DB needs a connection string.");

        try
        {
            using (IDbConnection conn = new SqlConnection(_dbConfiguration.AzureSqlConnectionString))
            {
                IEnumerable<T> dbResult =
                    await conn.QueryAsync<T>(sql, param: param, commandType: CommandType.StoredProcedure);

                if (dbResult.Any()) result.AddRange(dbResult);
            }
        }
        catch (Exception e)
        {
            Log.Error("Dapper Get List Errored", e);
        }

        return result;
    }

    public async ValueTask<T?> UpsertAsync<T>(string sql, object? dataObject)
    {
        T? result = default;

        if (_dbConfiguration == null) throw new ConfigurationException("Configuration is null. Azure DB needs a connection string.");

        try
        {
            using IDbConnection conn = new SqlConnection(_dbConfiguration.AzureSqlConnectionString);

            result = await conn.QueryFirstOrDefaultAsync<T>(sql, param: dataObject, commandType: CommandType.StoredProcedure);
        }
        catch (Exception e)
        {
            Log.Error("Dapper Upsert Errored", e);
        }

        return result;
    }

    public async ValueTask<bool> InvokeAsync(string sql, object? dataObject)
    {
        if (_dbConfiguration == null) throw new ConfigurationException("Configuration is null. Azure DB needs a connection string.");

        try
        {
            using IDbConnection conn = new SqlConnection(_dbConfiguration.AzureSqlConnectionString);

            int rowsAffected = await conn.QueryFirstOrDefaultAsync<int>(sql, param: dataObject, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }
        catch (Exception e)
        {
            Log.Error("Dapper Invoke Errored", e);
            return false;
        }
    }

    public async ValueTask InvokeNoContentAsync(string sql, object? dataObject)
    {
        if (_dbConfiguration == null) throw new ConfigurationException("Configuration is null. Azure DB needs a connection string.");

        try
        {
            using IDbConnection conn = new SqlConnection(_dbConfiguration.AzureSqlConnectionString);

            await conn.ExecuteAsync(sql, param: dataObject, commandType: CommandType.StoredProcedure);
        }
        catch (Exception e)
        {
            Log.Error("Dapper Invoke Errored", e);
        }
    } 

    public async ValueTask<List<EposCustomerOrdersDto>> SelectEposCustomerOrdersAsync(
        CancellationToken ct, 
        int? id = null, 
        bool? processed = null,
        bool? active = null,
        bool? errored = null,
        string? receiptNumber = null, 
        string? customerNumber = null,
        string? customerName = null,
        string? status = null,
        string? createdBy = null,
        DateTime? startDate = null)
    {
        using SqlConnection conn = new(_dbConfiguration.AzureSqlConnectionString);

        await conn.OpenAsync(ct);

        var parameters = new
        {
            id,
            processed,
            active,
            errored,
            receiptNumber,
            customerNumber,
            customerName,
            status,
            createdBy,
            startDate
        };

        try
        {
            var result = await conn.QueryAsync<EposCustomerOrdersDto>(
                "epos.Select_CustomerOrders",
                parameters,
                commandType: CommandType.StoredProcedure);

            return result.ToList();
        }
        catch (SqlException ex)
        {
            Log.Error($"({nameof(AzureSqlDataAccessClient)}) Sql exception from method {nameof(SelectEposCustomerOrdersAsync)}: {ex}");
            return new();
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(AzureSqlDataAccessClient)}) Exception from method {nameof(SelectEposCustomerOrdersAsync)}: {ex}");
            return new();
        }
    }

    public async ValueTask<EposCustomerOrdersDto> UpsertEposCustomerOrdersAsync(
        string username, 
        CancellationToken ct, 
        int? id = null, 
        bool? processed = null,
        bool? active = null,
        bool? errored = null,
        string? receiptNumber = null, 
        string? customerNumber = null,
        string? customerName = null,
        string? status = null,
        string? customerOrder = null, 
        string? productSnapshot = null)
    {
        EposCustomerOrdersDto result = new();

        using SqlConnection conn = new(_dbConfiguration.AzureSqlConnectionString);

        await conn.OpenAsync(ct);

        var parameters = new
        {
            id,
            processed,
            active,
            errored,
            receiptNumber,
            customerNumber,
            customerName,
            status,
            customerOrder,
            productSnapshot,
            username
        };

        try
        {
            var upsertResponse = await conn.QueryFirstOrDefaultAsync<EposCustomerOrdersDto>(
                "epos.Upsert_CustomerOrders",
                parameters,
                commandType: CommandType.StoredProcedure);

            if (upsertResponse is not null)
            {
                result = upsertResponse;
            }
            return result;
        }
        catch (SqlException ex)
        {
            Log.Error($"({nameof(AzureSqlDataAccessClient)}) Sql exception from method {nameof(UpsertEposCustomerOrdersAsync)}: {ex}");
            return result;
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(AzureSqlDataAccessClient)}) Exception from method {nameof(UpsertEposCustomerOrdersAsync)}: {ex}");
            return result;
        }
    }

    public async ValueTask<bool> DeleteEposCustomerOrdersAsync(int id, CancellationToken ct)
    {
        using SqlConnection conn = new(_dbConfiguration.AzureSqlConnectionString);

        await conn.OpenAsync(ct);

        var parameters = new
        {
            id
        };

        try
        {
            int executeResponse = await conn.ExecuteAsync(
                "epos.Delete_CustomerOrders",
                parameters,
                commandType: CommandType.StoredProcedure);

            return executeResponse == -1;
        }
        catch (SqlException ex)
        {
            Log.Error($"({nameof(AzureSqlDataAccessClient)}) Sql exception from method {nameof(DeleteEposCustomerOrdersAsync)}: {ex}");
            return false;
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(AzureSqlDataAccessClient)}) Exception from method {nameof(DeleteEposCustomerOrdersAsync)}: {ex}");
            return false;
        }
    }

    public async ValueTask<List<EposCustomerOrdersHistoricalDto>> SelectEposCustomerOrdersHistoricalAsync(CancellationToken ct)
    {
        using SqlConnection conn = new(_dbConfiguration.AzureSqlConnectionString);

        await conn.OpenAsync(ct);

        try
        {
            var result = await conn.QueryAsync<EposCustomerOrdersHistoricalDto>(
                "epos.Select_CustomerOrdersHistorical",
                null,
                commandType: CommandType.StoredProcedure);

            return result.ToList();
        }
        catch (SqlException ex)
        {
            Log.Error($"({nameof(AzureSqlDataAccessClient)}) Sql exception from method {nameof(SelectEposCustomerOrdersHistoricalAsync)}: {ex}");
            return new();
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(AzureSqlDataAccessClient)}) Exception from method {nameof(SelectEposCustomerOrdersHistoricalAsync)}: {ex}");
            return new();
        }
    }
}
