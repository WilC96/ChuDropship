using System.Text.Json.Serialization;

namespace Shared.Model.Interlink.CustomerHistory;

public record CustomerDetailsResponse
{
    [JsonPropertyName("CustomerDetailsResponse")]
    public CustomerDetailsResponseFirstChild? CustomerDetailsResponseFirstChild { get; set; }
}

public record CustomerDetailsResponseFirstChild
{
    [JsonPropertyName("ttOutput")]
    public CustomerDetailsResponseSecondChild? CustomerDetailsResponseSecondChild { get; set; }
}

public record CustomerDetailsResponseSecondChild
{
    [JsonPropertyName("ttOutputRow")]
    public List<CustomerDetail>? ManyCustomers { get; set; }

    [JsonPropertyName("ttOutputRow")]
    public CustomerDetail? SingleCustomer { get; set; }

    [JsonIgnore]
    public List<CustomerDetail> Customers => ManyCustomers ?? (SingleCustomer != null ? new List<CustomerDetail> { SingleCustomer } : new());
}

public record CustomerDetail
{
    [JsonPropertyName("CustomerRef")]
    public string? CustomerRef { get; set; }

    [JsonPropertyName("TitleCode")]
    public string? TitleCode { get; set; }

    [JsonPropertyName("FirstName")]
    public string? FirstName { get; set; }

    [JsonPropertyName("LastName")]
    public string? LastName { get; set; }

    [JsonPropertyName("AddressLine1")]
    public string? AddressLine1 { get; set; }

    [JsonPropertyName("PostCode")]
    public string? PostCode { get; set; }

    [JsonPropertyName("Country")]
    public string? Country { get; set; }

    [JsonPropertyName("LastSale")]
    public string? LastSale { get; set; }
}

public record CustomerDetailUsingDatetime
{
    [JsonPropertyName("CustomerRef")]
    public string? CustomerRef { get; set; }

    [JsonPropertyName("TitleCode")]
    public string? TitleCode { get; set; }

    [JsonPropertyName("FirstName")]
    public string? FirstName { get; set; }

    [JsonPropertyName("LastName")]
    public string? LastName { get; set; }

    [JsonPropertyName("AddressLine1")]
    public string? AddressLine1 { get; set; }

    [JsonPropertyName("PostCode")]
    public string? PostCode { get; set; }

    [JsonPropertyName("Country")]
    public string? Country { get; set; }

    [JsonPropertyName("LastSale")]
    public DateTime? LastSale { get; set; }
}
