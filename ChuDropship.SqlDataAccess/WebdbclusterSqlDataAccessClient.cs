using Microsoft.Extensions.Options;
using Serilog;
using Shared.Model.SSMS;
using Shared.Model.SSMS.StockEnquiry;
using System.Data.SqlClient;
using System.Data;
using Dapper;

namespace ChuDropship.SqlDataAccess;

public interface IWebdbclusterSqlDataAccessClient 
{
    ValueTask<List<StockEnquiryOldSpModel>> QueryOldStockEnquiryAsync(string userSearchTerm, CancellationToken ct);
}

public class WebdbclusterSqlDataAccessClient : IWebdbclusterSqlDataAccessClient
{
    private RetailBlConfiguration? _storeConfiguration;

    public WebdbclusterSqlDataAccessClient(
        IOptionsMonitor<RetailBlConfiguration> configuration)
    {
        if (configuration != null)
        {
            configuration.OnChange(e => _storeConfiguration = e);

            _storeConfiguration = configuration.CurrentValue;
        }
    }

    // Old Stock Enquiry
    public async ValueTask<List<StockEnquiryOldSpModel>> QueryOldStockEnquiryAsync(string userSearchTerm, CancellationToken ct)
    {
        using SqlConnection conn = new(_storeConfiguration?.WebdbclusterConnectionString);

        await conn.OpenAsync(ct);

        var parameters = new
        {
            searchTerm = userSearchTerm
        };

        try
        {
            var result = await conn.QueryAsync<StockEnquiryOldSpModel>(
                "[MVC5_Website].[stock].[Enquiry]", parameters, commandType: CommandType.StoredProcedure, commandTimeout: 5);

            return result.ToList();
        }
        catch (SqlException ex)
        {
            Log.Error($"({nameof(WebdbclusterSqlDataAccessClient)}) Sql exception from method {nameof(QueryOldStockEnquiryAsync)}: {ex}");
            return new List<StockEnquiryOldSpModel>();
        }
        catch (Exception ex)
        {
            Log.Error($"({nameof(WebdbclusterSqlDataAccessClient)}) Exception from method {nameof(QueryOldStockEnquiryAsync)}: {ex}");
            return new List<StockEnquiryOldSpModel>();
        }
    }
}
