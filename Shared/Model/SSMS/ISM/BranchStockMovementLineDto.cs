using System.ComponentModel.DataAnnotations;

namespace Shared.Model.SSMS.ISM;

public record BranchStockMovementLineDto
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int BranchStockMovementHeaderId { get; set; }

    [Required]
    [StringLength(50)]
    public string? Sku { get; set; }

    public decimal? Price { get; set; }

    [Required]
    public int? Qty { get; set; }

    [Required]
    [StringLength(300)]
    public string? Info { get; set; } = "New";

    public DateTime Created { get; set; } = DateTime.Now;

    [Required]
    [StringLength(300)]
    public string? CreatedBy { get; set; }

    public DateTime? Updated { get; set; }

    [StringLength(300)]
    public string? UpdatedBy { get; set; }
}
