using System.Text.Json.Serialization;

namespace Shared.Model.InternalApi.Cygnus;

public record CygnusItem
{
    [JsonPropertyName("alternativeItemCode")]
    public string? AlternativeItemCode { get; set; }

    [JsonPropertyName("amendedDate")]
    public long? AmendedDateAsUnix { get; set; }

    [JsonPropertyName("barcode")]
    public string? Barcode { get; set; }

    [JsonPropertyName("brandCode")]
    public string? BrandCode { get; set; }

    [JsonPropertyName("category1")]
    public string? Category1 { get; set; }

    [JsonPropertyName("costPrice")]
    public decimal? CostPrice { get; set; }

    [JsonPropertyName("departmentCode")]
    public string? DepartmentCode { get; set; }

    [JsonPropertyName("departmentName")]
    public string? DepartmentName { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("barcodes")]
    public List<string>? Barcodes { get; set; }

    [JsonPropertyName("discountAllowed")]
    public bool? DiscountAllowed { get; set; }

    [JsonPropertyName("itemCode")]
    public string? ItemCode { get; set; }

    [JsonPropertyName("linkedItemGroup1")]
    public string? LinkedItemGroup1 { get; set; }

    [JsonPropertyName("linkedItemGroup2")]
    public string? LinkedItemGroup2 { get; set; }

    [JsonPropertyName("normalPrice")]
    public decimal? NormalPrice { get; set; }

    [JsonPropertyName("productGroup")]
    public string? ProductGroup { get; set; }

    [JsonPropertyName("seasonCode")]
    public string? SeasonCode { get; set; }

    [JsonPropertyName("sectionCode")]
    public string? SectionCode { get; set; }

    [JsonPropertyName("sectionName")]
    public string? SectionName { get; set; }

    [JsonPropertyName("sellingPrice")]
    public decimal? SellingPrice { get; set; }

    [JsonPropertyName("stockRangeId")]
    public int? StockRangeId { get; set; }

    [JsonPropertyName("subSectionCode")]
    public string? SubSectionCode { get; set; }

    [JsonPropertyName("subSectionName")]
    public string? SubSectionName { get; set; }

    [JsonPropertyName("supplierCode")]
    public string? SupplierCode { get; set; }

    [JsonPropertyName("supplierName")]
    public string? SupplierName { get; set; }

    [JsonPropertyName("supplierReference")]
    public string? SupplierReference { get; set; }

    [JsonPropertyName("vatCode")]
    public string? VatCode { get; set; }

    [JsonPropertyName("productType")]
    public ProductType? ProductType { get; set; }

    [JsonPropertyName("suspended")]
    public bool? Suspended { get; set; }

    [JsonPropertyName("supplierCost")]
    public SupplierCost? SupplierCost { get; set; }

    [JsonPropertyName("stockItemLevel")]
    public StockItemLevel? StockItemLevel { get; set; }

    [JsonPropertyName("posGroupCode")]
    public int? PosGroupCode { get; set; }

    [JsonPropertyName("amendOptionDescription")]
    public bool? AmendOptionDescription { get; set; }

    [JsonPropertyName("archived")]
    public bool? Archived { get; set; }

    [JsonIgnore]
    public string? DateFromFulplu { get; set; }
}

public record ProductType
{
    [JsonPropertyName("code")]
    public int? Code { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

public record StockItemLevel
{
    [JsonPropertyName("allocatedQuantity")]
    public double? AllocatedQuantity { get; set; }

    [JsonPropertyName("backOrderQuantity")]
    public double? BackOrderQuantity { get; set; }

    [JsonPropertyName("freeStockQuantity")]
    public double? FreeStockQuantity { get; set; }

    [JsonPropertyName("onOrderQuantity")]
    public double? OnOrderQuantity { get; set; }

    [JsonPropertyName("physicalQuantity")]
    public double? PhysicalQuantity { get; set; }

    [JsonPropertyName("purchaseOrderAllocationQuantity")]
    public double? PurchaseOrderAllocationQuantity { get; set; }

    [JsonPropertyName("reservedQuantity")]
    public double? ReservedQuantity { get; set; }
}

public record SupplierCost
{
    [JsonPropertyName("supplierCostNumber")]
    public int? SupplierCostNumber { get; set; }

    [JsonPropertyName("supplierNumber")]
    public string? SupplierNumber { get; set; }

    [JsonPropertyName("leadTime")]
    public int? LeadTime { get; set; }

    [JsonPropertyName("directDelivery")]
    public bool? DirectDelivery { get; set; }
}