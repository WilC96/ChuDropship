namespace Shared.Model.Pages.Returns;

public record ReturnsHeader
{
    public int? Id { get; set; }
    public DateTime? PostingDate { get; set; }
    public string? Description { get; set; }
    public string? Reference { get; set; }
    public int? StatusId { get; set; }
    public DateTime Created { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? Updated { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsTest { get; set; }

    // custom
    public int? TotalLines { get; set; }
    public int? TotalUnits { get; set; }
}
