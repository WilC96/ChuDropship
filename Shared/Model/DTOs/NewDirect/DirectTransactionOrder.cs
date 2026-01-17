using System.Xml.Serialization;

namespace Shared.Model.DTOs.NewDirect;

[XmlRoot("Order")]
public record DirectTransactionOrder
{
    [XmlElement("OrderHeader")]
    public DirectTransactionOrderHeader OrderHeader { get; set; } = default!;

    [XmlElement("OrderLine")]
    public List<DirectTransactionOrderLine> OrderLines { get; set; } = default!;
}

public record DirectTransactionOrderHeader
{
    [XmlElement("Entity")]
    public string Entity { get; set; } = default!;

    [XmlElement("OrderNumber")]
    public string OrderNumber { get; set; } = default!;

    [XmlElement("CustomerPO")]
    public string CustomerPO { get; set; } = default!;

    [XmlElement("MediaCode")]
    public string MediaCode { get; set; } = default!;

    [XmlElement("Update")]
    public string Update { get; set; } = default!;

    [XmlElement("OrderDate")]
    public string OrderDate { get; set; } = default!;

    [XmlElement("PaidFor")]
    public string PaidFor { get; set; } = default!;

    [XmlElement("FutureReleasedate")]
    public string FutureReleasedate { get; set; } = default!;

    [XmlElement("ShipComplete")]
    public string ShipComplete { get; set; } = default!;

    [XmlElement("OrderTotal")]
    public string OrderTotal { get; set; } = default!;

    [XmlElement("OptionsShopperID")]
    public string OptionsShopperID { get; set; } = default!;

    [XmlElement("Currency")]
    public string Currency { get; set; } = default!;

    [XmlElement("OrderType")]
    public string OrderType { get; set; } = default!;

    [XmlElement("ShippingMethod")]
    public string ShippingMethod { get; set; } = default!;

    [XmlElement("SelectedNumber")]
    public string SelectedNumber { get; set; } = default!;

    [XmlElement("CCUser")]
    public string CCUser { get; set; } = default!;

    [XmlElement("CallCentreUser")]
    public string CallCentreUser { get; set; } = default!;

    [XmlElement("ReceiptNumber")]
    public string ReceiptNumber { get; set; } = default!;

    [XmlElement("TillNumber")]
    public string TillNumber { get; set; } = default!;

    [XmlElement("BillTo")]
    public DirectTransactionBillTo BillTo { get; set; } = default!;

    [XmlElement("CreditCard")]
    public string CreditCard { get; set; } = default!;

    [XmlElement("FutureReleaseDate")]
    public string FutureReleaseDate { get; set; } = default!;

    [XmlElement("ShipTo")]
    public DirectTransactionShipTo ShipTo { get; set; } = default!;
}

public record DirectTransactionBillTo
{
    [XmlElement("Address")]
    public DirectTransactionAddress Address { get; set; } = default!;

    [XmlElement("EmailOptIn")]
    public string EmailOptIn { get; set; } = default!;

    [XmlElement("CatalogOptIn")]
    public string CatalogOptIn { get; set; } = default!;

    [XmlElement("Rent")]
    public string Rent { get; set; } = default!;
}

public record DirectTransactionShipTo
{
    [XmlElement("Address")]
    public DirectTransactionAddress Address { get; set; } = default!;
}

public record DirectTransactionAddress
{
    [XmlElement("Title")]
    public string Title { get; set; } = default!;

    [XmlElement("Firstname")]
    public string Firstname { get; set; } = default!;

    [XmlElement("Surname")]
    public string Surname { get; set; } = default!;

    [XmlElement("Street")]
    public string Street { get; set; } = default!;

    [XmlElement("Address2")]
    public string Address2 { get; set; } = default!;

    [XmlElement("Address3")]
    public string Address3 { get; set; } = default!;

    [XmlElement("Town")]
    public string Town { get; set; } = default!;

    [XmlElement("County")]
    public string County { get; set; } = default!;

    [XmlElement("Postcode")]
    public string Postcode { get; set; } = default!;

    [XmlElement("Country")]
    public string Country { get; set; } = default!;
}

public record DirectTransactionOrderLine
{
    [XmlElement("VariantCode")]
    public string VariantCode { get; set; } = default!;

    [XmlElement("ProductCode")]
    public string ProductCode { get; set; } = default!;

    [XmlElement("Quantity")]
    public int Quantity { get; set; }

    [XmlElement("LineValue")]
    public decimal LineValue { get; set; }
}
