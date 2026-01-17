namespace Shared.Model.DTOs.NewDirect;

public record DirectTransaction
{
    public string? ReceiptNumber { get; set; }
    public string? AssistantNumber { get; set; }
    public string? SetDate { get; set; }

    public DirectTransactionCustomer? Customer { get; set; }
    public List<DirectTransactionProduct>? Products { get; set; }
}

public record DirectTransactionCustomer
{
    public string? CustomerNumber { get; set; }
    public string? Title { get; set; }
    public string? Initials { get; set; }
    public string? Forename { get; set; }
    public string? Surname { get; set; }
    public string? Street { get; set; }
    public string? AddressLine2 { get; set; }
    public string? AddressLine3 { get; set; }
    public string? Town { get; set; }
    public string? County { get; set; }
    public string? Country { get; set; }
    public string? PostCode { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? AllowMail { get; set; }
    public string? AllowEmail { get; set; }
    public string? Rent { get; set; }
}

public record DirectTransactionProduct
{
    public int? Qty { get; set; }
    public double? Price { get; set; }

    public string? Barcode { get; set; }
    public string? Sku { get; set; }

    // user interact
    public bool DirectCheckBox { get; set; }

    // from stock enquiry
    public string? ImageUrl { get; set; }
    public string? Name { get; set; }
    public string? Size { get; set; }
    public string? Colour { get; set; }
    public string? Gender { get; set; }
    public int? Stock { get; set; }
}

public record DirectTransactionInfo
{
    public string? DateAndTime { get; set; }
    public string? TillReceiptNumber { get; set; }
    public string? DirectNumber { get; set; }
    public string? CustomerNumber { get; set; }
    public string? OrderProcessedBy1 { get; set; }
    public string? OrderProcessedBy2 { get; set; }
}
