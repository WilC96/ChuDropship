using System;

namespace ChuDropship.GoodsIn.Entities.Interlink;

public class ConfirmationLine
{
    // DespatchLine.Id
    public int? Id { get; set; }

    // SKU
    public string? ProductId { get; set; }

    public int? QtyDelivered { get; set; }
    public int? QtyConfirmed { get; set; }

    // Style Text, Colour Text, Size Text
    public string? ProductDescription { get; set; }

    // Leave null..
    public string? From { get; set; }

    public int? PickLineId { get; set; }
}