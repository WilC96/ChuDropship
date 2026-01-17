using Newtonsoft.Json;
using ChuDropship.Extensions;

namespace Shared.Model.Interlink.Direct;

public record DirectCustomerOrderDetailResponse
{
    [JsonProperty("catalogue-code")]
    public string? CatalogueCode { get; set; }

    [JsonProperty("credit-addr-num")]
    public int? CreditAddrNum { get; set; }

    [JsonProperty("currency-code")]
    public string? CurrencyCode { get; set; }

    [JsonProperty("cust-num")]
    public int? CustNum { get; set; }

    [JsonProperty("customer-po")]
    public string? CustomerPo { get; set; }

    [JsonProperty("date-despatched")]
    public string? DateDespatched { get; set; }

    [JsonProperty("date-entered")]
    public string? DateEntered { get; set; }

    [JsonProperty("date-ordered")]
    public string? DateOrdered { get; set; }

    [JsonProperty("date-required")]
    public string? DateRequired { get; set; }

    [JsonProperty("desp-addr-num")]
    public int? DespAddrNum { get; set; }

    [JsonProperty("despatch-ref")]
    public string? DespatchRef { get; set; }

    [JsonProperty("disc-amount")]
    public double? DiscAmount { get; set; }

    [JsonProperty("disc-type")]
    public string? DiscType { get; set; }

    [JsonProperty("exchange-rate")]
    public double? ExchangeRate { get; set; }

    [JsonProperty("inv-addr-num")]
    public int? InvAddrNum { get; set; }

    [JsonProperty("key-id")]
    public string? KeyId { get; set; }

    [JsonProperty("lock-date")]
    public string? LockDate { get; set; }

    [JsonProperty("modified-by")]
    public string? ModifiedBy { get; set; }

    [JsonProperty("modified-on")]
    public string? ModifiedOn { get; set; }

    [JsonProperty("modified-time")]
    public string? ModifiedTime { get; set; }

    [JsonProperty("num-lines")]
    public int? NumLines { get; set; }

    [JsonProperty("order-type")]
    public string? OrderType { get; set; }

    [JsonProperty("prom-ind")]
    public string? PromInd { get; set; }

    [JsonProperty("s-order-ref")]
    public string? OrderRef { get; set; }

    [JsonProperty("ship-complete")]
    public bool ShipComplete { get; set; }

    [JsonProperty("ship-method")]
    public string? ShipMethod { get; set; }

    [JsonProperty("status-code")]
    public string? StatusCode { get; set; }

    [JsonProperty("sub-flag")]
    public bool SubFlag { get; set; }

    [JsonProperty("total-line-value")]
    public double? TotalLineValue { get; set; }

    [JsonProperty("total-tax")]
    public double? TotalTax { get; set; }

    [JsonProperty("vat-payable")]
    public bool VatPayable { get; set; }

    [JsonProperty("vehicle-reg")]
    public string? VehicleReg { get; set; }

    [JsonProperty("warehouse")]
    public string? Warehouse { get; set; }

    [JsonProperty("total-weight")]
    public double? TotalWeight { get; set; }

    [JsonProperty("total-charges")]
    public double? TotalCharges { get; set; }

    [JsonProperty("total-order-value")]
    public double? TotalOrderValue { get; set; }

    [JsonProperty("credited-to-rebate")]
    public double? CreditedToRebate { get; set; }

    [JsonProperty("backordered")]
    public bool Backordered { get; set; }

    [JsonProperty("priority")]
    public bool Priority { get; set; }

    [JsonProperty("entered-by")]
    public string? EnteredBy { get; set; }

    [JsonProperty("consign-no")]
    public string? ConsignNo { get; set; }

    [JsonProperty("condition")]
    public string? Condition { get; set; }

    [JsonProperty("alloc-weight")]
    public double? AllocWeight { get; set; }

    [JsonProperty("lines")]
    public List<DirectCustomerOrderLine>? Lines { get; set; }

    [JsonProperty("otext")]
    public List<DirectCustomerOrderOtext>? Otext { get; set; }

    [JsonProperty("event")]
    public List<DirectCustomerOrderEvent>? Event { get; set; }

    [JsonProperty("payment")]
    public List<DirectCustomerOrderPayment>? Payment { get; set; }

    [JsonProperty("orderDetails")]
    [JsonConverter(typeof(FirstItemOfArrayJsonConverter<DirectCustomerOrderDetails>))]
    public DirectCustomerOrderDetails? OrderDetails { get; set; }

    [JsonProperty("despatchHeader")]
    public List<DirectCustomerOrderDespatchHeader>? DespatchHeader { get; set; }

    [JsonProperty("deliveryAddress")]
    [JsonConverter(typeof(FirstItemOfArrayJsonConverter<DirectCustomerOrderDeliveryAddress>))]
    public DirectCustomerOrderDeliveryAddress? DeliveryAddress { get; set; }
}

public record DirectCustomerOrderLine
{
    [JsonProperty("s-order-ref")]
    public string? OrderRef { get; set; }

    [JsonProperty("line-no")]
    public int? LineNo { get; set; }

    [JsonProperty("status-code")]
    public string? StatusCode { get; set; }

    [JsonProperty("desp-addr-num")]
    public int? DespAddrNum { get; set; }

    [JsonProperty("ship-method")]
    public string? ShipMethod { get; set; }

    [JsonProperty("warehouse")]
    public string? Warehouse { get; set; }

    [JsonProperty("product-code")]
    public string? ProductCode { get; set; }

    [JsonProperty("qty-ordered")]
    public double? QtyOrdered { get; set; }

    [JsonProperty("gross-price")]
    public double? GrossPrice { get; set; }

    [JsonProperty("line-value")]
    public double? LineValue { get; set; }

    [JsonProperty("tax-amount")]
    public double? TaxAmount { get; set; }

    [JsonProperty("line-ind")]
    public string? LineInd { get; set; }

    [JsonProperty("date-despatched")]
    public string? DateDespatched { get; set; }

    [JsonProperty("date-entered")]
    public string? DateEntered { get; set; }

    [JsonProperty("date-ordered")]
    public string? DateOrdered { get; set; }

    [JsonProperty("date-required")]
    public string? DateRequired { get; set; }

    [JsonProperty("despatch-ref")]
    public string? DespatchRef { get; set; }

    [JsonProperty("qty-allocated")]
    public double? QtyAllocated { get; set; }

    [JsonProperty("qty-despatched")]
    public double? QtyDespatched { get; set; }

    [JsonProperty("qty-os")]
    public double? QtyOs { get; set; }

    [JsonProperty("modified-by")]
    public string? ModifiedBy { get; set; }

    [JsonProperty("modified-on")]
    public string? ModifiedOn { get; set; }

    [JsonProperty("modified-time")]
    public string? ModifiedTime { get; set; }

    [JsonProperty("net-price")]
    public double? NetPrice { get; set; }

    [JsonProperty("disc-amount")]
    public double? DiscAmount { get; set; }

    [JsonProperty("line-weight")]
    public double? LineWeight { get; set; }

    [JsonProperty("qty-expect-to-pick")]
    public double? QtyExpectToPick { get; set; }

    [JsonProperty("cost")]
    public double? Cost { get; set; }

    [JsonProperty("tax-code")]
    public string? TaxCode { get; set; }

    [JsonProperty("line-disc-amount")]
    public double? LineDiscAmount { get; set; }

    [JsonProperty("line-disc-pcnt")]
    public double? LineDiscPcnt { get; set; }

    [JsonProperty("line-gross-price")]
    public double? LineGrossPrice { get; set; }

    [JsonProperty("line-net-price")]
    public double? LineNetPrice { get; set; }

    [JsonProperty("cust-num")]
    public int? CustNum { get; set; }

    [JsonProperty("products")]
    [JsonConverter(typeof(FirstItemOfArrayJsonConverter<DirectCustomerOrderProduct>))]
    public DirectCustomerOrderProduct? Product { get; set; }
}

public record DirectCustomerOrderOtext
{
    [JsonProperty("s-order-ref")]
    public string? OrderRef { get; set; }

    [JsonProperty("line-no")]
    public int? LineNo { get; set; }

    [JsonProperty("doc-position")]
    public string? DocPosition { get; set; }

    [JsonProperty("text-type")]
    public string? TextType { get; set; }

    [JsonProperty("document-code")]
    public string? DocumentCode { get; set; }

    [JsonProperty("text-buffer")]
    public string? TextBuffer { get; set; }

    [JsonProperty("modified-by")]
    public string? ModifiedBy { get; set; }

    [JsonProperty("modified-on")]
    public string? ModifiedOn { get; set; }

    [JsonProperty("modified-time")]
    public string? ModifiedTime { get; set; }
}

public record DirectCustomerOrderEvent
{
    [JsonProperty("s-order-ref")]
    public string? SOrderRef { get; set; }

    [JsonProperty("status-code")]
    public string? StatusCode { get; set; }

    [JsonProperty("event-type")]
    public string? EventType { get; set; }

    [JsonProperty("event-user")]
    public string? EventUser { get; set; }

    [JsonProperty("event-date")]
    public string? EventDate { get; set; }

    [JsonProperty("event-time")]
    public int? EventTime { get; set; }
}

public record DirectCustomerOrderPayment
{
    [JsonProperty("s-order-ref")]
    public string? SOrderRef { get; set; }

    [JsonProperty("provider")]
    public string? Provider { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }

    [JsonProperty("transaction-id")]
    public string? TransactionId { get; set; }
}

public record DirectCustomerOrderDetails
{
    [JsonProperty("orderRef")]
    public string? OrderRef { get; set; }

    [JsonProperty("orderStatusDescription")]
    public string? OrderStatusDescription { get; set; }

    [JsonProperty("orderDeliveryDescription")]
    public string? OrderDeliveryDescription { get; set; }
}

public record DirectCustomerOrderDespatchHeader
{
    [JsonProperty("catalogue-code")]
    public string? CatalogueCode { get; set; }

    [JsonProperty("credit-addr-num")]
    public int? CreditAddrNum { get; set; }

    [JsonProperty("currency-code")]
    public string? CurrencyCode { get; set; }

    [JsonProperty("cust-num")]
    public int? CustNum { get; set; }

    [JsonProperty("customer-po")]
    public string? CustomerPo { get; set; }

    [JsonProperty("date-despatched")]
    public string? DateDespatched { get; set; }

    [JsonProperty("date-entered")]
    public string? DateEntered { get; set; }

    [JsonProperty("date-ordered")]
    public string? DateOrdered { get; set; }

    [JsonProperty("date-required")]
    public string? DateRequired { get; set; }

    [JsonProperty("desp-addr-num")]
    public int? DespAddrNum { get; set; }

    [JsonProperty("despatch-ref")]
    public string? DespatchRef { get; set; }

    [JsonProperty("disc-amount")]
    public double? DiscAmount { get; set; }

    [JsonProperty("disc-type")]
    public string? DiscType { get; set; }

    [JsonProperty("exchange-rate")]
    public double? ExchangeRate { get; set; }

    [JsonProperty("inv-addr-num")]
    public int? InvAddrNum { get; set; }

    [JsonProperty("key-id")]
    public string? KeyId { get; set; }

    [JsonProperty("lock-date")]
    public string? LockDate { get; set; }

    [JsonProperty("modified-by")]
    public string? ModifiedBy { get; set; }

    [JsonProperty("modified-on")]
    public string? ModifiedOn { get; set; }

    [JsonProperty("modified-time")]
    public string? ModifiedTime { get; set; }

    [JsonProperty("num-lines")]
    public int? NumLines { get; set; }

    [JsonProperty("order-type")]
    public string? OrderType { get; set; }

    [JsonProperty("prom-ind")]
    public string? PromInd { get; set; }

    [JsonProperty("s-order-ref")]
    public string? SOrderRef { get; set; }

    [JsonProperty("ship-complete")]
    public bool ShipComplete { get; set; }

    [JsonProperty("ship-method")]
    public string? ShipMethod { get; set; }

    [JsonProperty("status-code")]
    public string? StatusCode { get; set; }

    [JsonProperty("sub-flag")]
    public bool SubFlag { get; set; }

    [JsonProperty("total-line-value")]
    public double? TotalLineValue { get; set; }

    [JsonProperty("total-line-value-os")]
    public double? TotalLineValueOs { get; set; }

    [JsonProperty("total-tax")]
    public double? TotalTax { get; set; }

    [JsonProperty("total-tax-os")]
    public double? TotalTaxOs { get; set; }

    [JsonProperty("vat-payable")]
    public bool VatPayable { get; set; }

    [JsonProperty("vehicle-reg")]
    public string? VehicleReg { get; set; }

    [JsonProperty("warehouse")]
    public string? Warehouse { get; set; }

    [JsonProperty("total-weight")]
    public double? TotalWeight { get; set; }

    [JsonProperty("total-weight-os")]
    public double? TotalWeightOs { get; set; }

    [JsonProperty("total-charges")]
    public double? TotalCharges { get; set; }

    [JsonProperty("total-charges-os")]
    public double? TotalChargesOs { get; set; }

    [JsonProperty("total-order-value")]
    public double? TotalOrderValue { get; set; }

    [JsonProperty("total-order-value-os")]
    public double? TotalOrderValueOs { get; set; }

    [JsonProperty("credited-to-rebate")]
    public double? CreditedToRebate { get; set; }

    [JsonProperty("backordered")]
    public bool Backordered { get; set; }

    [JsonProperty("priority")]
    public bool Priority { get; set; }

    [JsonProperty("entered-by")]
    public string? EnteredBy { get; set; }

    [JsonProperty("consign-no")]
    public string? ConsignNo { get; set; }

    [JsonProperty("authorisation_message")]
    public string? AuthorisationMessage { get; set; }

    [JsonProperty("condition")]
    public string? Condition { get; set; }

    [JsonProperty("authorisation_status")]
    public string? AuthorisationStatus { get; set; }

    [JsonProperty("alloc-weight")]
    public double? AllocWeight { get; set; }

    [JsonProperty("author-code")]
    public string? AuthorCode { get; set; }

    [JsonProperty("total-cost")]
    public double? TotalCost { get; set; }

    [JsonProperty("despatchLine")]
    public List<DirectCustomerOrderDespatchLine>? DespatchLines { get; set; }

    [JsonProperty("despatchLot")]
    public List<DirectCustomerOrderDespatchLot>? DespatchLots { get; set; }
}

public record DirectCustomerOrderDespatchLine
{
    [JsonProperty("despatch-ref")]
    public string? DespatchRef { get; set; }

    [JsonProperty("desp-line")]
    public int? DespLine { get; set; }

    [JsonProperty("s-order-ref")]
    public string? SOrderRef { get; set; }

    [JsonProperty("line-no")]
    public int? LineNo { get; set; }

    [JsonProperty("status-code")]
    public string? StatusCode { get; set; }

    [JsonProperty("desp-addr-num")]
    public int? DespAddrNum { get; set; }

    [JsonProperty("ship-method")]
    public string? ShipMethod { get; set; }

    [JsonProperty("warehouse")]
    public string? Warehouse { get; set; }

    [JsonProperty("product-code")]
    public string? ProductCode { get; set; }

    [JsonProperty("qty-ordered")]
    public double? QtyOrdered { get; set; }

    [JsonProperty("gross-price")]
    public double? GrossPrice { get; set; }

    [JsonProperty("line-value")]
    public double? LineValue { get; set; }

    [JsonProperty("tax-amount")]
    public double? TaxAmount { get; set; }

    [JsonProperty("line-ind")]
    public string? LineInd { get; set; }

    [JsonProperty("date-despatched")]
    public string? DateDespatched { get; set; }

    [JsonProperty("date-entered")]
    public string? DateEntered { get; set; }

    [JsonProperty("date-ordered")]
    public string? DateOrdered { get; set; }

    [JsonProperty("date-required")]
    public string? DateRequired { get; set; }

    [JsonProperty("qty-allocated")]
    public double? QtyAllocated { get; set; }

    [JsonProperty("qty-despatched")]
    public double? QtyDespatched { get; set; }

    [JsonProperty("qty-os")]
    public double? QtyOs { get; set; }

    [JsonProperty("line-value-os")]
    public double? LineValueOs { get; set; }

    [JsonProperty("tax-amount-os")]
    public double? TaxAmountOs { get; set; }

    [JsonProperty("modified-by")]
    public string? ModifiedBy { get; set; }

    [JsonProperty("modified-on")]
    public string? ModifiedOn { get; set; }

    [JsonProperty("modified-time")]
    public string? ModifiedTime { get; set; }

    [JsonProperty("net-price")]
    public double? NetPrice { get; set; }

    [JsonProperty("disc-amount")]
    public double? DiscAmount { get; set; }

    [JsonProperty("line-weight")]
    public double? LineWeight { get; set; }

    [JsonProperty("line-weight-os")]
    public double? LineWeightOs { get; set; }

    [JsonProperty("cost")]
    public double? Cost { get; set; }

    [JsonProperty("tax-code")]
    public string? TaxCode { get; set; }

    [JsonProperty("qty-expect-to-pick")]
    public double? QtyExpectToPick { get; set; }
}

public record DirectCustomerOrderDespatchLot
{
    [JsonProperty("lot-ref")]
    public String? Reference { get; set; }

    [JsonProperty("s-order-ref")]
    public String? OrderReference { get; set; }

    [JsonProperty("despatch-ref")]
    public String? DespatchReference { get; set; }

    [JsonProperty("picker")]
    public String? PickedBy { get; set; }

    [JsonProperty("packed")]
    public String? PackedBy { get; set; }
}

public record DirectCustomerOrderDeliveryAddress
{
    [JsonProperty("cust-num")]
    public Int32? CustNum { get; set; }

    [JsonProperty("address-num")]
    public Int32? AddressNum { get; set; }

    [JsonProperty("status-code")]
    public String? StatusCode { get; set; }

    [JsonProperty("title-code")]
    public String? TitleCode { get; set; }

    [JsonProperty("salutation")]
    public String? Salutation { get; set; }

    [JsonProperty("firstname")]
    public String? Firstname { get; set; }

    [JsonProperty("surname")]
    public String? Surname { get; set; }

    [JsonProperty("address-1")]
    public String? Address1 { get; set; }

    [JsonProperty("address-2")]
    public String? Address2 { get; set; }

    [JsonProperty("address-3")]
    public String? Address3 { get; set; }

    [JsonProperty("town")]
    public String? Town { get; set; }

    [JsonProperty("county")]
    public String? County { get; set; }

    [JsonProperty("country-code")]
    public String? CountryCode { get; set; }

    [JsonProperty("postcode")]
    public String? Postcode { get; set; }

    [JsonProperty("phone-no")]
    public String? PhoneNo { get; set; }

    [JsonProperty("fax-no")]
    public String? FaxNo { get; set; }

    [JsonProperty("comments")]
    public String? Comments { get; set; }

    [JsonProperty("modified-by")]
    public String? ModifiedBy { get; set; }

    [JsonProperty("modified-on")]
    public String? ModifiedOn { get; set; }

    [JsonProperty("modified-time")]
    public String? ModifiedTime { get; set; }

    [JsonProperty("addr-ref-1")]
    public String? AddrRef1 { get; set; }

    [JsonProperty("addr-ref-2")]
    public String? AddrRef2 { get; set; }

    [JsonProperty("evening-no")]
    public String? EveningNo { get; set; }

    [JsonProperty("email")]
    public String? Email { get; set; }

    [JsonProperty("surname-sdx")]
    public String? SurnameSdx { get; set; }

    [JsonProperty("postcode-strip")]
    public String? PostcodeStrip { get; set; }

    [JsonProperty("phone-strip")]
    public String? PhoneStrip { get; set; }

    [JsonProperty("address-1-strip")]
    public String? Address1Strip { get; set; }
}

public record DirectCustomerOrderProduct
{
    [JsonProperty("product-code")]
    public String? ProductCode { get; set; }

    [JsonProperty("style-code")]
    public String? StyleCode { get; set; }

    [JsonProperty("commodity-code")]
    public String? CommodityCode { get; set; }

    [JsonProperty("description")]
    public String? Description { get; set; }

    [JsonProperty("price")]
    public Double? Price { get; set; }

    [JsonProperty("standard-cost")]
    public Double? StandardCost { get; set; }

    [JsonProperty("prod-group")]
    public String? ProdGroup { get; set; }

    [JsonProperty("custom-code")]
    public String? CustomCode { get; set; }

    [JsonProperty("force-custom")]
    public bool ForceCustom { get; set; }

    [JsonProperty("order-uom")]
    public String? OrderUom { get; set; }

    [JsonProperty("average-wght")]
    public Double? AverageWght { get; set; }

    [JsonProperty("height")]
    public Double? Height { get; set; }

    [JsonProperty("width")]
    public Double? Width { get; set; }

    [JsonProperty("length")]
    public Double? Length { get; set; }

    [JsonProperty("ph-code")]
    public String? PhCode { get; set; }

    [JsonProperty("status-code")]
    public String? StatusCode { get; set; }

    [JsonProperty("tax-flag")]
    public bool TaxFlag { get; set; }

    [JsonProperty("tax-code")]
    public String? TaxCode { get; set; }

    [JsonProperty("disc-flag")]
    public bool DiscFlag { get; set; }

    [JsonProperty("disp-flag")]
    public bool DispFlag { get; set; }

    [JsonProperty("stock-flag")]
    public bool StockFlag { get; set; }

    [JsonProperty("serial-flag")]
    public bool SerialFlag { get; set; }

    [JsonProperty("ship-flag")]
    public bool ShipFlag { get; set; }

    [JsonProperty("set-header-flag")]
    public bool SetHeaderFlag { get; set; }

    [JsonProperty("comp-num")]
    public Int32? CompNum { get; set; }

    [JsonProperty("division")]
    public Int32? Division { get; set; }

    [JsonProperty("department")]
    public Int32? Department { get; set; }

    [JsonProperty("modified-by")]
    public String? ModifiedBy { get; set; }

    [JsonProperty("modified-on")]
    public String? ModifiedOn { get; set; }

    [JsonProperty("modified-time")]
    public String? ModifiedTime { get; set; }

    [JsonProperty("filename")]
    public String? Filename { get; set; }

    [JsonProperty("warehouse")]
    public String? Warehouse { get; set; }

    [JsonProperty("average-cost")]
    public Double? AverageCost { get; set; }

    [JsonProperty("last-po-price")]
    public Double? LastPoPrice { get; set; }
}
