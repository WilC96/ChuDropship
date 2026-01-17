namespace ChuDropship.Client.BigCommerce;

public class BigCommerceConfiguration
{
    public string? DefaultStore { get; set; }
    public IEnumerable<StoreConfiguration>? Stores { get; set; }
    public StockServiceConfiguration? StockService { get; set; }
}
public class StoreConfiguration
{
    public string? Name { get; set; }
    public string? BaseUri { get; set; }
    public string? AccessToken { get; set; }
    public string? ApiKey { get; set; }
    public string? ClientId { get; set; }
    public string? StoreHash { get; set; }
}

public class StoreLiveConfiguration : StoreConfiguration
{
}

public class StoreSandboxConfiguration : StoreConfiguration
{
}

public class StockServiceConfiguration
{
    public int? MaxParallelism { get; set; }
}
