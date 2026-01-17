using System;
namespace Shared.Model.SSMS;

public class RetailBlConfiguration
{
    public string? IntranetConnectionString { get; set; }
    public string? WebdbclusterConnectionString { get; set; }
    public string? AzureSqlConnectionString { get; set; }
    public string? ChuDropshipMSbcSqlConnectionString { get; set; }
    public bool TestMode { get; set; }

    public bool SwitchFromIntranetToAzure { get; set; }
}
