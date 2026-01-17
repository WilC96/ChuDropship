using System;

namespace ChuDropship.GoodsIn.Entities.Deliveries;

public class DeliveryDTO
{
    public int DespatchHeaderId { get; set; }
    public string? DespatchRef { get; set; }
    public string? Site { get; set; }
    public string? Branch { get; set; }
    public DateTime? TranDateTime { get; set; }
    public string? Who { get; set; }
    public string? PickNumber { get; set; }

    public string? ConfSite { get; set; }
    public DateTime? ConfDateTime { get; set; }
    public string? ConfWho { get; set; }

    public int? TotalExpectedQty { get; set; }
    public int? TotalConfirmedQty { get; set; }
    public decimal? TotalExpectedCost { get; set; }
    public decimal? TotalConfirmedCost { get; set; }

    public bool IsConfirmed => !string.IsNullOrWhiteSpace(ConfSite);
}