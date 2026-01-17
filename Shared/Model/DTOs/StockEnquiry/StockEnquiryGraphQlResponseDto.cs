namespace Shared.Model.DTOs.StockEnquiry;

public record StockEnquiryGraphQlResponseDto
{
    public string ProductSearchQuery { get; set; } = default!;

    public int ResultsCount { get; set; }

    public long LoadTime { get; set; }

    public List<StockEnquiryProductSearchDto> StockEnquiryProducts { get; set; } = default!;
}
