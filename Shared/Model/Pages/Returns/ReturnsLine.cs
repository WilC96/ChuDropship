namespace Shared.Model.Pages.Returns;

public record ReturnsLine
{
    public int? Id { get; set; }
    public int? HeaderId { get; set; }
    public string? Sku { get; set; }
    public int? Qty { get; set; }
    public string? LocationCode { get; set; }
    public string? BinCode { get; set; }
    public string? LineNote { get; set; }
    public DateTime Created { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? Updated { get; set; }
    public string? UpdatedBy { get; set; }

    // for customisation in the UI
    public string? ProductDescription { get; set; }
}
