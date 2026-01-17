namespace Shared.Model.SSMS.Direct;

public record EposCustomerOrdersHistoricalDto
{
    public int Id { get; set; }
    public string ReceiptNumber { get; set; } = default!;
    public bool? IsSuccessful { get; set; }
    public int? RetryCount { get; set; }
    public bool? ReachedMaxRetry { get; set; }
    public string? ResponseDescription { get; set; }
    public string? HttpStatusCode { get; set; }
    public string? StatusDescription { get; set; }
    public DateTime Created { get; set; }
    public string CreatedBy { get; set; } = default!;
}
