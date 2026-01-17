using System;

namespace ChuDropship.GoodsIn.Entities.Deliveries;

public class DeliveryLine
{
    public int Id { get; set; }
    public int DeliveryId { get; set; }
    public int QtyDelivered { get; set; }
    public int? QtyConfirmed { get; set; }
    public string SKU { get; set; } = default!;
    public string Barcode { get; set; } = default!;
    public string ProductName { get; set; } = default!;
    public decimal Price { get; set; }
    public decimal Cost { get; set; }
    public string ProductType { get; set; } = default!;
}