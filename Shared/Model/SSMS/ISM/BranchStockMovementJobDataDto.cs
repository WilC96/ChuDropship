namespace Shared.Model.SSMS.ISM;

public record BranchStockMovementJobDataDto
{
    public BranchStockMovementHeaderDto Header { get; set; } = default!;
    public List<BranchStockMovementLineDto> Lines { get; set; } = default!;
}
