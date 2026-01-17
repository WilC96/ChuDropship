using Microsoft.Extensions.Options;
using Serilog;
using Shared.Model.SSMS;

namespace ChuDropship.SqlDataAccess.Ordering.Itinerary;

public interface ICarrierBagsQueries
{
    ValueTask<bool> UpsertCarrierBagsAsync(
        string product,
        string description,
        string enabled,
        string orderingEmailAddress,
        int maxAllowedOrderSize,
        int boxQty,
        int? ordinal,
        string? branchType,
        CancellationToken ct);
}

public sealed class CarrierBagsQueries : ICarrierBagsQueries
{
    private readonly IGenericSqlQueryClient _queryClient;

    private volatile RetailBlConfiguration? _config;

    public CarrierBagsQueries(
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

    public async ValueTask<bool> UpsertCarrierBagsAsync(
        string product,
        string description,
        string enabled,
        string orderingEmailAddress,
        int maxAllowedOrderSize,
        int boxQty,
        int? ordinal,
        string? branchType,
        CancellationToken ct)
    {
        bool isSuccessful = false;
        try
        {
            string? connectionString = _config?.IntranetConnectionString;
            string query = UpsertCarrierBagsQuery(
                product,
                description,
                enabled,
                orderingEmailAddress,
                maxAllowedOrderSize,
                boxQty,
                ordinal,
                branchType);

            isSuccessful = await _queryClient.UpsertAsyncAsync(connectionString, query, ct);
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(UpsertCarrierBagsAsync)} Errored: {ex.Message}");
        }

        return isSuccessful;
    }


    private string UpsertCarrierBagsQuery(
        string product,
        string description,
        string enabled,
        string orderingEmailAddress,
        int maxAllowedOrderSize,
        int boxQty,
        int? ordinal,
        string? branchType)
    {
        string query = $@"INSERT INTO [Chu].[dbo].[CarrierBag]
        (
            [Product], 
            [Description], 
            [Enabled], 
            [OrderingEmailAddress], 
            [MaxAllowedOrderSize], 
            [BoxQty], 
            [Ordinal], 
            [BranchType]
        )
        VALUES 
        (
            '{product}',
            '{description}',
            '{enabled}',
            '{orderingEmailAddress}',
            {maxAllowedOrderSize},
            {boxQty},
            {ordinal},
            '{branchType}'
        );";

        return query;
    }
}
