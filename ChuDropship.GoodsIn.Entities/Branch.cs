using System;

namespace ChuDropship.GoodsIn.Entities;

public class Branch
{
    public string? Name { get; set; }
    public string? BranchCode { get; set; }
    public int? NumberOfTills { get; set; }
    public string? AreaManager { get; set; }
    public bool? AllowDirectRequests { get; set; }
    public bool? AllowOverseasDirects { get; set; }
    public string? Area { get; set; }
    public string? Type { get; set; }
}
