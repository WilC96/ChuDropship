using System;
using System.Collections.Generic;

namespace ChuDropship.GoodsIn.Entities.Deliveries;

public class Delivery
{
    public int DespatchHeaderId { get; set; }
    public string? DespatchRef { get; set; }
    public string? Site { get; set; }
    public string? Branch { get; set; }
    public DateTime? TranDateTime { get; set; }
    public string? PickNumber { get; set; }

    public string? ConfSite { get; set; }
    public DateTime? ConfDateTime { get; set; }
    public string? ConfWho { get; set; }
    public int LineCount { get; set; }

    public IEnumerable<DeliveryLine>? DeliveryLines { get; set; } = default!;
}