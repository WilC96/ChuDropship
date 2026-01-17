using System;
using System.Linq;

namespace ChuDropship.GoodsIn.Entities.Deliveries;

public class NewDeliveryDto : Delivery
{
    public int? TotalExpectedQty
    {
        get => DeliveryLines!.Sum(c => c.QtyDelivered);
    }

    public int? TotalConfirmedQty
    {
        get => DeliveryLines!.Sum(c => c.QtyConfirmed);
    }

    public decimal? TotalExpectedCost
    {
        get => DeliveryLines!.Sum(c => c.Price * c.QtyDelivered);
    }

    public decimal? TotalConfirmedCost
    {
        get => DeliveryLines!.Where(c => c.QtyConfirmed > 0).Sum(c => c.QtyConfirmed * c.Price);
    }

    public bool IsConfirmed => !string.IsNullOrWhiteSpace(ConfSite);
}