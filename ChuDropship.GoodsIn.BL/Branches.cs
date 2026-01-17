using Microsoft.Extensions.Options;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using ChuDropship.GoodsIn.Entities;
using Shared.Model.SSMS;

namespace ChuDropship.GoodsIn.BL;

public interface IBranches
{
    Task<List<Entities.Branch>> GetBranchesAsync(CancellationToken cancellationToken, bool fromDeliveryCheckPieSelection = false);
    Task<Entities.Branch?> GetBranchByCodeAsync(string branchCode, CancellationToken cancellationToken);
}

public class Branches : IBranches
{
    private RetailBlConfiguration? _configuration;
    private IEmailer? _emailer { get; set; }

    public Branches(IOptionsMonitor<RetailBlConfiguration>? configuration = null, IEmailer? emailer = null)
    {
        _emailer = emailer;

        if (configuration != null)
        {
            configuration.OnChange(e => _configuration = e);

            _configuration = configuration.CurrentValue;
        }
    }

    public async Task<List<Entities.Branch>> GetBranchesAsync(CancellationToken cancellationToken, bool fromDeliveryCheckPieSelection = false)
    {
        List<Entities.Branch> result = new List<Branch>();

        if (cancellationToken.IsCancellationRequested || _configuration == null || _emailer == null) return result;

        try
        {
            using (SqlConnection conn = new SqlConnection(_configuration.IntranetConnectionString))
            {
                await conn.OpenAsync(cancellationToken);

                SqlDataReader reader = BranchQuery(conn, fromDeliveryCheckPieSelection: fromDeliveryCheckPieSelection);

                if (reader.HasRows)
                {
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        Entities.Branch branch = Parse(reader);

                        result.Add(branch);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            string errorMessage = $"Failed to get branches from DB. {ex.Message}";
            await _emailer.SendErrorAlert(errorMessage, cancellationToken);
            throw;
        }

        return result;
    }

    public async Task<Entities.Branch?> GetBranchByCodeAsync(string branchCode, CancellationToken cancellationToken)
    {
        Entities.Branch? result = null;

        if (cancellationToken.IsCancellationRequested || _configuration == null || _emailer == null) return result;

        try
        {
            using (SqlConnection conn = new SqlConnection(_configuration.IntranetConnectionString))
            {
                await conn.OpenAsync(cancellationToken);

                SqlDataReader reader = BranchQuery(conn, branchCode);

                if (reader.HasRows)
                {
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        result = Parse(reader);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            string errorMessage = $"Failed to get branch {branchCode} from DB. {ex.Message}";
            await _emailer.SendErrorAlert(errorMessage, cancellationToken);
        }

        return result;
    }

    public SqlDataReader BranchQuery(SqlConnection conn, string? branchCode = null, bool fromDeliveryCheckPieSelection = false)
    {
        StringBuilder sql = new StringBuilder();

        if (fromDeliveryCheckPieSelection)
        {
            sql.Append("SELECT * FROM [Branch] WHERE ([Channel] = 'Retail' OR [Channel] = 'None') AND [Active] = 1");
        }
        else
        {
            sql.Append("SELECT * FROM [Branch] WHERE [Channel] = 'Retail' AND [Active] = 1");
        }

        if (!string.IsNullOrWhiteSpace(branchCode))
        {
            sql.Append(" AND [Branch] = @branch");
        }

        sql.Append(" ORDER BY [Branch] ASC");


        using (SqlCommand cmd = conn.CreateCommand())
        {
            cmd.CommandText = sql.ToString();

            if (!string.IsNullOrWhiteSpace(branchCode))
            {
                SqlParameter branchParam = new SqlParameter();
                branchParam.ParameterName = "@branch";
                branchParam.Direction = ParameterDirection.Input;
                branchParam.DbType = DbType.String;
                branchParam.Size = 3;
                branchParam.Value = branchCode;

                cmd.Parameters.Add(branchParam);
            }

            return cmd.ExecuteReader();
        }
    }

    public Entities.Branch Parse(SqlDataReader reader)
    {
        Entities.Branch result = new Branch();

        result.BranchCode = reader["Branch"] + "";
        result.Name = reader["Name"] + "";

        return result;
    }
}
