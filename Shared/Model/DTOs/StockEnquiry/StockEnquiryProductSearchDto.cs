namespace Shared.Model.DTOs.StockEnquiry;

public record StockEnquiryProductSearchDto
{
    public List<string?>? Images { get; set; } = default!;

    public string? UrlOriginal { get; set; } = default!;

    public string? Sku { get; set; } = default!;

    public string? Barcode { get; set; }

    public string? Name { get; set; } = default!;

    public string? Price { get; set; } = default!;

    public string? Gender { get; set; } = default!;

    public string? Colour { get; set; } = default!;

    public string? Size { get; set; } = default!;

    public bool? InStock { get; set; }

    public int? Stock { get; set; }
}

