using System.ComponentModel.DataAnnotations;

namespace Shared.Model.DTOs.StockEnquiry;

public record StockSearchModelDto
{
    [Required]
    public string StockSearchQuery { get; set; } = default!;
}

public record StockSearchModelLooseDto
{
    public string StockSearchQuery { get; set; } = default!;
}
