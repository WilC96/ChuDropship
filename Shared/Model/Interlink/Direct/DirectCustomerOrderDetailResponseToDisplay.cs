namespace Shared.Model.Interlink.Direct;

public record DirectCustomerOrderDetailResponseToDisplay
{
    public int? CustomerNumber { get; set; }

    public string? DateDespatched { get; set; } // get from header

    public DirectCustomerOrderDeliveryAddressToDisplay? DeliverTo { get; set; }

    public List<DirectCustomerOrderLineToDisplay> Lines { get; set; } = default!;
}

public record DirectCustomerOrderDeliveryAddressToDisplay
{
    public string? Salutation { get; set; }

    public string? Address1 { get; set; }

    public string? Address2 { get; set; }

    public string? Address3 { get; set; }

    public string? Town { get; set; }

    public string? County { get; set; }

    public string? CountryCode { get; set; }

    public string? PostCode { get; set; }

    public string? PhoneNo { get; set; }
}

public record DirectCustomerOrderLineToDisplay //get from products and header lines
{
    public string? Description { get; set; }

    public string? ProductCode { get; set; }

    public string? DespatchRef { get; set; }

    public int? DespLine { get; set; }

    public string? StatusCode { get; set; }

    public double? QtyOrdered { get; set; }

    public string? DateDespatched { get; set; }
}
