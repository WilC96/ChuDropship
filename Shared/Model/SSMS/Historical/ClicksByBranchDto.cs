namespace Shared.Model.SSMS.Historical;

public record ClicksByBranchDto
{
    public string? ButtonClicked { get; set; }
    public int? ClickCount { get; set; }
}
