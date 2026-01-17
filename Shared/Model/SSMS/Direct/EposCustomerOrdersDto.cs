namespace Shared.Model.SSMS.Direct;

public record EposCustomerOrdersDto
{
    public int Id { get; set; }
    public string ReceiptNumber { get; set; } = default!;
    public string? CustomerNumber { get; set; }
    public string? CustomerName { get; set; }
    public string? Status { get; set; }
    public string CustomerOrder { get; set; } = default!;
    public string ProductSnapshot { get; set; } = default!;
    public bool Processed { get; set; }
    public bool Active { get; set; }
    public bool Errored { get; set; }
    public DateTime Created { get; set; }
    public string CreatedBy { get; set; } = default!;
    public DateTime? Updated { get; set; }
    public string? UpdatedBy { get; set; }
}
