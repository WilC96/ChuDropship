using System.ComponentModel.DataAnnotations;

namespace Shared.Model.SSMS.ISM;

public record BranchStockMovementHeaderDto
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(10)]
    public string? SiteFrom { get; set; }

    [StringLength(100)]
    public string? SiteFromLabel { get; set; }

    [Required]
    [StringLength(10)]
    public string? SiteTo { get; set; }

    [StringLength(100)]
    public string? SiteToLabel { get; set; }

    public int? StatusId { get; set; }

    public int? TotalUnits { get; set; }

    public decimal? TotalValue { get; set; }

    public DateTime Created { get; set; }

    [Required]
    [StringLength(300)]
    public string? CreatedBy { get; set; }

    public DateTime? Updated { get; set; }

    [StringLength(300)]
    public string? UpdatedBy { get; set; }

    public string? Description { get; set; }
}
