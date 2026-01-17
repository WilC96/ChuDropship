using Dapper;
using Microsoft.Extensions.Options;
using Shared.Model.SSMS;
using Shared.Model.SSMS.GoodsIn;

namespace ChuDropship.SqlDataAccess.GoodsIn;

public interface IGoodsInIntranetSql
{
    ValueTask<List<BranchGoodsInLineModel>> GetDespatchLinesByRefAsync(string despatchReference, CancellationToken ct);

    ValueTask<bool> UpdateHeaderStatusAsync(CancellationToken ct, int headerId, int statusId);
}

public sealed class GoodsInIntranetSql : IGoodsInIntranetSql
{
    private readonly IIntranetSqlDataAccessClient _intranetClient;
    private RetailBlConfiguration? _configuration;

    public GoodsInIntranetSql(
        IIntranetSqlDataAccessClient client,
        IOptionsMonitor<RetailBlConfiguration> configuration)
    {
        _intranetClient = client;

        if (configuration != null)
        {
            configuration.OnChange(e => _configuration = e);

            _configuration = configuration.CurrentValue;
        }
    }

    public async ValueTask<List<BranchGoodsInLineModel>> GetDespatchLinesByRefAsync(string despatchReference, CancellationToken ct)
    {
        if (ct.IsCancellationRequested || _intranetClient is null) return new();

        var parameters = new DynamicParameters();
        parameters.Add("@despatchRef", despatchReference);

        var response = await _intranetClient.GetListAsync<BranchGoodsInLineModel>("[dbo].[spBranchGoodsIn_GetDespatchLinesByRef]", parameters, _configuration?.SwitchFromIntranetToAzure ?? true);

        return response?.ToList() ?? new();
    }

    public async ValueTask<bool> UpdateHeaderStatusAsync(CancellationToken ct, int headerId, int statusId)
    {
        bool result = false;

        DynamicParameters parameters = new();
        parameters.Add("@id", headerId);
        parameters.Add("@statusId", statusId);

        if (ct.IsCancellationRequested) return result;

        if (_intranetClient != null)
        {
            result = await _intranetClient.InvokeAsync("[dbo].[spBranchGoodsIn_UpsertHeaderStatus]", parameters, _configuration?.SwitchFromIntranetToAzure ?? true);
        }

        return result;
    }
}
