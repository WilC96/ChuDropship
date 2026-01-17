using System.ComponentModel.DataAnnotations;

namespace Shared.Model.DTOs.GoodsIn;

public record DespatchRefModelDto
{
    [Required]
    public string? DespatchRef { get; set; } = default!;
}
