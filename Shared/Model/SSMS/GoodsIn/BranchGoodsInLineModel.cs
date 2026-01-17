namespace Shared.Model.SSMS.GoodsIn;

public record BranchGoodsInLineModel
{
    public int Id { get; set; }
    public int BranchGoodsInHeaderId { get; set; }
    public string? ProductId { get; set; }
    public int? QtyDelivered { get; set; }
    public int? QtyConfirmed { get; set; }
    public decimal? Value { get; set; }
    public int? PickLineId { get; set; }
}
