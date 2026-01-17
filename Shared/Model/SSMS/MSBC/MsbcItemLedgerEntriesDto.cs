namespace Shared.Model.SSMS.MSBC;

public record MsbcItemLedgerEntriesDto(
    string? ItemCode,
    string? VariantCode,
    int Quantity);
