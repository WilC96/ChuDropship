namespace Shared.Model.SSMS.StockAdjustments;

public record StockAdjustmentLineDto(
    int? Id,
    int? HeaderId,
    int? Qty,
    string? SKU,
    string? LocationCode,
    string? BinCode,
    string? LineNote,
    DateTime Created,
    string? CreatedBy,
    DateTime? Updated,
    string? UpdatedBy);
