namespace Shared.Model.SSMS.StockAdjustments;

public record StockAdjustmentHeaderDto(
    int? Id,
    DateTime? PostingDate,
    string? Description,
    string? Reference,
    int? StatusId,
    bool? IsActive,
    DateTime Created,
    string? CreatedBy,
    DateTime? Updated,
    string? UpdatedBy,
    bool? IsTest,
    int? TypeId,
    int? ReasonId);
