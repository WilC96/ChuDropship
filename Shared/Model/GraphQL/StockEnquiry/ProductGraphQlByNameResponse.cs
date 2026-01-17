using System.Text.Json.Serialization;

namespace Shared.Model.GraphQL.StockEnquiry;

public record RootProductObjectResponse
{
    [JsonPropertyName("data")]
    public Data? Data { get; set; }
}

public record Data
{
    [JsonPropertyName("site")]
    public Site? Site { get; set; }
}

public record Site
{
    [JsonPropertyName("search")]
    public Search? Search { get; set; }
}

public record Search
{
    [JsonPropertyName("searchProducts")]
    public SearchProducts? SearchProducts { get; set; }
}

public record SearchProducts
{
    [JsonPropertyName("products")]
    public Products? Products { get; set; }
}

public record Products
{
    [JsonPropertyName("edges")]
    public List<Edge>? ProductEdges { get; set; }

    [JsonPropertyName("pageInfo")]
    public ProductPageInfo? ProductPageInfo { get; set; }

    [JsonPropertyName("collectionInfo")]
    public CollectionInfo? CollectionInfo { get; set; }
}

public record ProductPageInfo
{
    [JsonPropertyName("hasNextPage")]
    public bool? HasNextPage { get; set; }

    [JsonPropertyName("hasPreviousPage")]
    public bool? HasPreviousPage { get; set; }

    [JsonPropertyName("startCursor")]
    public string? StartCursor { get; set; }

    [JsonPropertyName("endCursor")]
    public string? EndCursor { get; set; }
}

public record CollectionInfo
{
    [JsonPropertyName("totalItems")]
    public long? TotalItems { get; set; }
}

public record Edge
{
    [JsonPropertyName("name")]
    public string? ProductName { get; set; }

    [JsonPropertyName("node")]
    public EdgeNode? EdgeNode { get; set; }
}

public record EdgeNode
{
    [JsonPropertyName("upc")]
    public string? Upc { get; set; }

    [JsonPropertyName("variants")]
    public Variants? Variants { get; set; }

    [JsonPropertyName("customFields")]
    public CustomFields? CustomFields { get; set; }

    [JsonPropertyName("prices")]
    public PriceTypes? Prices { get; set; }

    [JsonPropertyName("images")]
    public Images? Images { get; set; }

    [JsonPropertyName("defaultImage")]
    public DefaultImage? DefaultImage { get; set; }
}

public record CustomFields
{
    [JsonPropertyName("edges")]
    public List<CustomFieldEdge>? CustomFieldEdges { get; set; }
}

public record PriceTypes
{
    [JsonPropertyName("price")]
    public PriceDetails? Price { get; set; }

    [JsonPropertyName("priceRange")]
    public PriceRange? Range { get; set; }

    [JsonPropertyName("salePrice")]
    public PriceDetails? SalePrice { get; set; }

    [JsonPropertyName("retailPrice")]
    public PriceDetails? RetailPrice { get; set; }

    [JsonPropertyName("saved")]
    public PriceDetails? Saved { get; set; }
}

public record PriceRange
{
    [JsonPropertyName("min")]
    public PriceDetails? Min { get; set; }

    [JsonPropertyName("max")]
    public PriceDetails? Max { get; set; }
}

public record Images
{
    [JsonPropertyName("edges")]
    public List<EdgeWithImageNode>? ImagesNodes { get; set; }
}

public record EdgeWithImageNode
{
    [JsonPropertyName("node")]
    public NodeImageUrl? EdgeNode { get; set; }
}

public record NodeImageUrl
{
    [JsonPropertyName("url")]
    public string? Url { get; set; }
}

public record DefaultImage
{
    [JsonPropertyName("urlOriginal")]
    public string? UrlOriginal { get; set; }
}

public record VariantDefaultImage
{
    [JsonPropertyName("url")]
    public string? UrlWithParam { get; set; }

    [JsonPropertyName("urlOriginal")]
    public string? UrlOriginal { get; set; }
}

public record Variants
{
    [JsonPropertyName("edges")]
    public List<VariantEdge>? VariantEdges { get; set; }
}

public record VariantEdge
{
    [JsonPropertyName("node")]
    public VariantNode? VariantNode { get; set; }
}

public record VariantNode
{
    [JsonPropertyName("sku")]
    public string? Sku { get; set; }

    [JsonPropertyName("upc")]
    public string? Upc { get; set; }

    [JsonPropertyName("options")]
    public Options? Options { get; set; }

    [JsonPropertyName("inventory")]
    public VariantInventory? VariantInventory { get; set; }
}

public record Options
{
    [JsonPropertyName("edges")]
    public List<OptionEdge>? OptionEdges { get; set; }
}

public record PriceDetails
{
    [JsonPropertyName("value")]
    public decimal? Value { get; set; }

    [JsonPropertyName("currencyCode")]
    public string? CurrencyCode { get; set; }
}

public record VariantInventory
{
    [JsonPropertyName("isInStock")]
    public bool IsInStock { get; set; }
}

public record OptionEdge
{
    [JsonPropertyName("node")]
    public OptionNode? OptionNode { get; set; }
}

public record OptionNode
{
    [JsonPropertyName("displayName")]
    public string? DisplayName { get; set; }

    [JsonPropertyName("values")]
    public OptionNodeValues? OptionNodeValues { get; set; }
}

public record OptionNodeValues
{
    [JsonPropertyName("edges")]
    public List<EdgeWithNode>? OptionNodeValuesEdgeList { get; set; }
}

public record EdgeWithNode
{
    [JsonPropertyName("node")]
    public Node? EdgeNode { get; set; }
}

public record Node
{
    [JsonPropertyName("label")]
    public string? Label { get; set; }
}

public record CustomFieldEdge
{
    [JsonPropertyName("node")]
    public CustomFieldNode? CustomFieldNode { get; set; }
}

public record CustomFieldNode
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("value")]
    public string? Value { get; set; }
}