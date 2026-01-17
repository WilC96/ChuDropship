namespace Shared.Model.DTOs.ISM;

public record IsmProductLine
{
    public int? Id { get; set; }
    public string? SKU { get; set; }
    public string? Barcode { get; set; }
    public decimal? Price { get; set; }
    public int Qty { get; set; }

    public string? Gender { get; set; }

    public string? StyleText { get; set; }
    public string? ColourText { get; set; }
    public string? SizeText { get; set; }

    public string ProductName { get => $"{StyleText} - {ColourText} - {SizeText}"; }
}
