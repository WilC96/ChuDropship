namespace Shared.Model.SSMS.MSBC;

public record MsbcItemBarcodesDto(
    string? ItemNo,
    string? VariantNo,
    string? SKU,
    string? Barcode,
    string? Description,
    bool? StockedItem,
    decimal? CurrentPrice);
