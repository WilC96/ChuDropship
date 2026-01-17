using System;

namespace ChuDropship.GoodsIn.Entities;

public struct ConfirmationSummary
{
    public int? Id { get; set; }
    public int? BranchGoodsInHeaderId { get; set; }
    public int? TotalExpectedQty { get; set; }
    public int? TotalConfirmedQty { get; set; }
    public decimal? TotalExpectedCost { get; set; }
    public decimal? TotalConfirmedCost { get; set; }
}