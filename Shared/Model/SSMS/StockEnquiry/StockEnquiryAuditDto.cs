namespace Shared.Model.SSMS.StockEnquiry;

public record StockEnquiryAuditDto
{
    public string SearchTerm { get; set; } = default!;

    public int ResultsCount { get; set; }

    public int LoadTime { get; set; }

    public DateTime Created { get; set; }

    public string CreatedBy { get; set; } = default!;
}
