using Microsoft.Extensions.Options;
using Serilog;
using Shared.Model.SSMS;

namespace ChuDropship.SqlDataAccess.StockAdjustments;

public interface IStockAdjustmentQueries
{
    ValueTask UpsertCreatePutawayAsync(
        int id,
        bool value,
        CancellationToken ct);
}

public class StockAdjustmentQueries : IStockAdjustmentQueries
{
    private readonly IGenericSqlQueryClient _queryClient;

    private volatile RetailBlConfiguration? _config;

    public StockAdjustmentQueries(
        IGenericSqlQueryClient queryClient,
        IOptionsMonitor<RetailBlConfiguration> config)
    {
        _queryClient = queryClient;

        if (config != null)
        {
            _config = config.CurrentValue;
            config.OnChange(newConfig =>
            {
                if (newConfig != null)
                {
                    Interlocked.Exchange(ref _config, newConfig);
                }
            });
        }
    }

    public async ValueTask UpsertCreatePutawayAsync(
        int id,
        bool value,
        CancellationToken ct)
    {
        try
        {
            string? connectionString = _config?.AzureSqlConnectionString;
            string query = UpsertCreatePutawayQuery(id, value);

            _ = await _queryClient.UpsertAsyncAsync(connectionString, query, ct);
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(UpsertCreatePutawayAsync)} Errored: {ex.Message}");
        }
    }

    private string UpsertCreatePutawayQuery(int id, bool value)
    {
        string query = $@"
        UPDATE [businesscentral].[StockAdjustmentsHeader]
        SET [CreatePutaway] = {(value ? "1" : "0")}
        WHERE [Id] = {id};";

        return query;
    }
}
