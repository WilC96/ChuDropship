namespace Shared.Model.SSMS.StockEnquiry;

public record StockEnquiryOldSpModel
{
    public string SKU { get; set; } = default!;
    public string? Barcode { get; set; }
    public string? Gender { get; set; }
    public string? Description { get; set; }
    public string? SearchKeyWords { get; set; }
    public string? Colour { get; set; }
    public string? Size { get; set; }
    public int? Free { get; set; }
    public DateTime? Expected { get; set; }
}
