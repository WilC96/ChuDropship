using Microsoft.Extensions.Options;
using Serilog;
using Shared.Model.SSMS;
using Shared.Model.SSMS.IntranetServerChuDropshipDb;
using System.Data.SqlClient;

namespace ChuDropship.SqlDataAccess.IntranetServer;

public interface IBranchTableIntranet
{
    public ValueTask<bool> GetIsBranchBusinessCentral(string? branchCode);

    public ValueTask<List<IntranetChuDropshipBranchDto>?> GetFromBranchAsync(string? branchCode = null);
}

public sealed class BranchTableIntranet : IBranchTableIntranet
{
    // If using stored procedures (currently no)
    private readonly IIntranetSqlDataAccessClient _intranetClient;

    private RetailBlConfiguration? _storeConfiguration;

    public BranchTableIntranet(
        IIntranetSqlDataAccessClient client,
        IOptionsMonitor<RetailBlConfiguration> configuration)
    {
        _intranetClient = client;

        if (configuration != null)
        {
            configuration.OnChange(e => _storeConfiguration = e);

            _storeConfiguration = configuration.CurrentValue;
        }
    }

    public async ValueTask<bool> GetIsBranchBusinessCentral(string? branchCode)
    {
        try
        {
            if (string.IsNullOrEmpty(branchCode))
            {
                return false;
            }

            var branchDataList = await GetFromBranchAsync(branchCode);
            var branchData = branchDataList?.FirstOrDefault();

            if (branchData is null)
            {
                return false;
            }

            if (branchData.IsBC == true)
            {
                return true;
            }

            if (branchData.MigrationDate.HasValue && branchData.MigrationDate.Value.Date <= DateTime.Today)
            {
                return true;
            }
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(GetIsBranchBusinessCentral)} Errored. {ex.Message}");
        }

        return false;
    }

    public async ValueTask<List<IntranetChuDropshipBranchDto>?> GetFromBranchAsync(string? branchCode = null)
    {
        var resultAll = new List<IntranetChuDropshipBranchDto>();
        string? connectionString = _storeConfiguration?.IntranetConnectionString;

        if (string.IsNullOrEmpty(connectionString))
        {
            Log.Error($"{nameof(GetFromBranchAsync)} Errored. Connection string is not configured.");
            return null;
        }

        const string query = "SELECT TOP 100 * FROM [dbo].[Branch]";

        try
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var branch = new IntranetChuDropshipBranchDto
                            {
                                BranchId = reader["Branch"].ToString(),
                                Name = reader["Name"].ToString(),
                                Area = reader["Area"].ToString(),
                                Channel = reader["Channel"].ToString(),
                                Currency = reader["Currency"].ToString(),
                                Type = reader["Type"].ToString(),
                                Postcode = reader["Postcode"].ToString(),
                                HasFootfallCounter = reader["HasFootfallCounter"] as bool?,
                                NumberOfTills = reader["NumberOfTills"] as int?,
                                ExternalIP = reader["ExternalIP"].ToString(),
                                Active = reader["Active"] as bool?,
                                AllowDirectRequests = reader["AllowDirectRequests"] as bool?,
                                AllowOverseasDirect = reader["AllowOverseasDirect"] as bool?,
                                AllowTimesheetEntry = (bool)reader["AllowTimesheetEntry"],
                                ManagerPassword = reader["ManagerPassword"].ToString(),
                                Telephone = reader["Telephone"].ToString(),
                                County = reader["County"].ToString(),
                                AddressLine1 = reader["AddressLine1"].ToString(),
                                Use365 = reader["Use365"] as bool?,
                                UsePortal = reader["UsePortal"] as bool?,
                                IsBC = reader["IsBC"] as bool?,
                                MigrationDate = reader["MigrationDate"] as DateTime?
                            };
                            resultAll.Add(branch);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Log.Error($"{nameof(GetFromBranchAsync)} Errored. {ex.Message}");
        }

        return !string.IsNullOrEmpty(branchCode) ? resultAll.Where(b => b.BranchId?.Contains(branchCode, StringComparison.InvariantCultureIgnoreCase) ?? false).ToList() : resultAll;
    }
}
