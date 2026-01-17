using Microsoft.Extensions.Options;
using Serilog;
using Shared.Model.SSMS;
using System.Data.SqlClient;

namespace ChuDropship.SqlDataAccess.MSBC;

public interface IReadOnlyMsbcFactSalesService
{
    ValueTask GetOrderDetailsByCustomerRef(
        string? customerRef,
        CancellationToken ct);
}

public sealed class MsbcFactSalesService : IReadOnlyMsbcFactSalesService
{
    private readonly IGenericSqlQueryClient _queryClient;
    private volatile RetailBlConfiguration? _config;

    public MsbcFactSalesService(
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

    public async ValueTask GetOrderDetailsByCustomerRef(
        string? customerRef,
        CancellationToken ct)
    {
        if (string.IsNullOrEmpty(customerRef))
        {
            Log.Error($"{nameof(GetOrderDetailsByCustomerRef)} Errored. No SKU provided");
            // return
        }

        string? connectionString = _config?.ChuDropshipMSbcSqlConnectionString;
        string query = GetOrderDetailsByCustomerRefQuery(customerRef!);

        var response = await _queryClient.GetListAsync(connectionString, query, AnyDto, ct);
    }

    private string AnyDto(SqlDataReader reader)
    {
        return "";
    }

    private string GetOrderDetailsByCustomerRefQuery(string customerRef)
    {
        string query = $@"
            SELECT *
            FROM [DW_Live].[dbo].[FactSales] as fs
            join DimOptionsCustomer as doc on doc.OptionsCustomerKey = fs.OptionsCustomerKey
            where OptionsCustomerRef = '{customerRef}'";

        return query;
    }
}
