using System;
using System.Collections.Generic;

namespace ChuDropship.GoodsIn.Entities.Interlink;

public class Confirmation
{
    // DespatchHeader.Id
    public int? Id { get; set; }

    public string? Site { get; set; }

    // Despatch reference
    public string? GoodsReceivedNote { get; set; }

    // Date of confirmation
    public DateTime? DateTimeReceived { get; set; }

    public string? PickingRef { get; set; }

    // DespatchHeader.Who
    public string? From { get; set; }

    public IEnumerable<ConfirmationLine>? Lines { get; set; }
}