using ChuDropship.Client.BigCommerce.GraphQL;
using ChuDropship.Client.Interlink;
using ChuDropship.OpeningTimes.BL.Services.Clients.Requestors;
using ChuDropship.StockEnquiry.BL;
using Serilog;
using Shared.Model.BigCommerce.OpeningTimes;
using Shared.Model.DTOs.NewDirect;
using Shared.Model.DTOs.StockEnquiry;
using Shared.Model.Interlink.CustomerHistory;
using Shared.Model.SSMS.StockEnquiry;

namespace ChuDropship.Direct.BL;

public interface IDirectTransactionBuilderService
{
    Task<List<DirectTransaction>> GetTransactionsFromDatAsync(string path, CancellationToken ct);

    Task<List<DirectTransactionProduct>?> HandleTransactionProductsAsync(List<DirectTransactionProduct>? originalProducts, CancellationToken ct);

    Task<List<DirectStoreAddressDto>> GetDeliveryToSelectAsync(
        DirectTransaction? currentTransaction, 
        List<DirectStoreAddressDto> deliverToCustom, 
        string? branchCode, 
        CancellationToken ct);

    Task<List<string>> GetDatOrAudLinesOnlyAsync(string? path);
}

public sealed class DirectTransactionBuilderService : IDirectTransactionBuilderService
{
    private readonly IInterlinkClient? _interlinkClient;

    private readonly IGraphQlClient? _graphQlClient;

    private readonly IOldStockEnquiryService? _oldStockEnquiryService;

    private readonly ILocationClient? _locationClient;

    public DirectTransactionBuilderService(
        IInterlinkClient? interlinkClient,
        IGraphQlClient? graphQlClient,
        IOldStockEnquiryService? oldStockEnquiryService,
        ILocationClient locationClient
        )
    {
        _interlinkClient = interlinkClient;
        _graphQlClient = graphQlClient;
        _oldStockEnquiryService = oldStockEnquiryService;
        _locationClient = locationClient;
    }

    public async Task<List<DirectTransaction>> GetTransactionsFromDatAsync(string? path, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(path))
        {
            return new();
        }

        string[] datLines = File.ReadAllLines(path);
        List<DirectTransaction> transactions = new();

        DirectTransaction? currentTransaction = null;
        DirectTransactionCustomer? currentCustomer = null;
        List<DirectTransactionProduct>? CurrentProducts = new();

        foreach (string line in datLines)
        {
            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            if (line.StartsWith("B0"))
            {
                if (currentTransaction != null)
                {
                    if (DirectTransactionStaticHelper.ShouldGetCustomerFromInterlink(currentCustomer))
                    {
                        DirectTransactionCustomer? mappedCustomerData = await GetCustomerFromInterlinkAsync(currentCustomer!.CustomerNumber!, ct);

                        if (mappedCustomerData is not null)
                        {
                            currentCustomer = mappedCustomerData;
                        }
                    }

                    List<DirectTransactionProduct>? products = new();

                    if (CurrentProducts.Any())
                    {
                        products.AddRange(CurrentProducts);
                    }

                    currentTransaction.Customer = currentCustomer;
                    currentTransaction.Products = products;

                    CurrentProducts.Clear();
                    currentCustomer = null;
                    transactions.Add(currentTransaction);
                }

                try
                {
                    currentTransaction = DirectTransactionBuilderStaticHelper.MapToDirectTransaction(line);
                }
                catch (Exception)
                {
                    currentTransaction = DirectTransactionBuilderStaticHelper.MapWithSubstring(line);
                }
            }
            else if (line.StartsWith("L"))
            {
                if (currentCustomer == null)
                {
                    currentCustomer = new();
                }

                DirectTransactionStaticHelper.ParseCustomerLine(line, currentCustomer);
            }
            else if (line.StartsWith("D"))
            {
                var product = DirectTransactionStaticHelper.ParseProductLine(line);

                if (product is not null && !string.IsNullOrEmpty(product.Sku))
                {
                    CurrentProducts.Add(product);
                }
            }
        }

        if (currentTransaction != null)
        {
            transactions.Add(currentTransaction);
        }

        // Handle last transaction
        if (currentTransaction != null && currentCustomer != null)
        {
            if (DirectTransactionStaticHelper.ShouldGetCustomerFromInterlink(currentCustomer))
            {
                DirectTransactionCustomer? mappedCustomerData = await GetCustomerFromInterlinkAsync(currentCustomer!.CustomerNumber!, ct);

                if (mappedCustomerData is not null)
                {
                    currentCustomer = mappedCustomerData;
                }
            }

            List<DirectTransactionProduct>? products = new();

            if (CurrentProducts.Any())
            {
                products.AddRange(CurrentProducts);
            }

            currentTransaction.Customer = currentCustomer;
            currentTransaction.Products = products;
        }

        return transactions;
    }

    public async Task<List<DirectTransactionProduct>?> HandleTransactionProductsAsync(List<DirectTransactionProduct>? originalProducts, CancellationToken ct)
    {
        List<DirectTransactionProduct>? result = new();

        if (originalProducts is null || !originalProducts.Any())
        {
            return result;
        }

        foreach (DirectTransactionProduct? product in originalProducts.Where(p => !string.IsNullOrEmpty(p.Sku)))
        {
            StockEnquiryProductSearchDto? productFromStockEnquiry = null;

            try
            {
                productFromStockEnquiry = await GetProductFromStockEnquiryAsync(product.Sku!, ct);
            }
            catch (Exception e)
            {
                Log.Error($"{nameof(DirectTransactionBuilderService)} has errored: {e}");
                return null;
            }

            for (int i = 0; i < product.Qty; i++)
            {
                DirectTransactionProduct processedProduct = new()
                {
                    Qty = 1,
                    Price = product.Price,
                    Barcode = product.Barcode,
                    Sku = product.Sku,
                    DirectCheckBox = false,
                };

                if (productFromStockEnquiry is not null)
                {
                    if (productFromStockEnquiry.Images is not null && productFromStockEnquiry.Images.Any())
                    {
                        processedProduct.ImageUrl = productFromStockEnquiry.Images.First();
                    }
                    processedProduct.Name = productFromStockEnquiry.Name;
                    processedProduct.Stock = productFromStockEnquiry.Stock;
                    processedProduct.Size = productFromStockEnquiry.Size;
                    processedProduct.Colour = productFromStockEnquiry.Colour;
                    processedProduct.Gender = productFromStockEnquiry.Gender;
                }

                result.Add(processedProduct);
            }
        }
        return result;
    }

    public async Task<List<DirectStoreAddressDto>> GetDeliveryToSelectAsync(
        DirectTransaction? currentTransaction, 
        List<DirectStoreAddressDto> deliverToCustom, 
        string? branchCode, 
        CancellationToken ct)
    {
        List<DirectStoreAddressDto> result = new();

        var locationsResponse = _locationClient is null ? null : await _locationClient.GetLocationsAsync(ct, limit: 200, page: 1);

        Location? currentAddress = null;

        if (locationsResponse is not null && locationsResponse.Any())
        {
            if (!string.IsNullOrEmpty(branchCode))
            {
                currentAddress = locationsResponse?.Where(l => !string.IsNullOrEmpty(l.Code)).FirstOrDefault(l => l.Code!.Contains(branchCode, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                currentAddress = DirectTransactionStaticHelper.GetHeadOfficeLocation();
            }

            if (currentAddress is not null)
            {
                deliverToCustom.Add(new()
                {
                    Label = currentAddress.Label,
                    Code = currentAddress.Code,
                    Address = currentAddress.Address
                });
            }

            if (currentTransaction is not null && currentTransaction.Customer is not null)
            {
                deliverToCustom.Add(DirectTransactionStaticHelper.GetCustomerAddressToSelect(currentTransaction));
            }

            foreach (var location in locationsResponse!.Where(l => !string.IsNullOrEmpty(l.Label) && !l.Label.Contains("Default", StringComparison.OrdinalIgnoreCase)))
            {
                result.Add(new()
                {
                    Label = location.Label,
                    Code = location.Code,
                    Address = location.Address
                });
            }
        }

        return result;
    }

    public async Task<List<string>> GetDatOrAudLinesOnlyAsync(string? path)
    {
        if (string.IsNullOrEmpty(path) || !await DirectTransactionStaticPathWorker.CheckFileExistsWithTimeoutAsync(path, 2000))
        {
            return new();
        }

        string[] datLines = File.ReadAllLines(path);
        List<string> result = new();

        foreach (string line in datLines)
        {
            result.Add(line);
        }

        return result;
    }

    private async Task<DirectTransactionCustomer?> GetCustomerFromInterlinkAsync(string customerNumber, CancellationToken ct)
    {
        CustomerOrder? customerFromInterlink = null;
        DirectTransactionCustomer? mappedCustomerData = null;

        var customerOrderDetailsResponse = _interlinkClient is null ? null : await _interlinkClient.GetCustomerOrdersAsync(customerNumber, ct);

        if (customerOrderDetailsResponse?.CustomerDetailsResponseFirstChild?.CustomerDetailsResponseSecondChild?.TtOutputRow is not null)
        {
            customerFromInterlink = customerOrderDetailsResponse.CustomerDetailsResponseFirstChild.CustomerDetailsResponseSecondChild.TtOutputRow.Where(c => !string.IsNullOrEmpty(c.Seq))
                    .FirstOrDefault(c => c.Seq!.Equals("0000000"));
        }

        if (customerFromInterlink is not null)
        {
            mappedCustomerData = DirectTransactionStaticHelper.MapInterlinkResponseToCustomer(customerFromInterlink);
        }

        return mappedCustomerData;
    }

    private async Task<StockEnquiryProductSearchDto?> GetProductFromStockEnquiryAsync(string sku, CancellationToken ct)
    {
        StockEnquiryProductSearchDto? result = null;

        StockEnquiryProductSearchDto? productFromBc = null;

        StockEnquiryGraphQlResponseDto? searchedProductsResponse = null;

        try
        {
            searchedProductsResponse = _graphQlClient is null ?
            null : await _graphQlClient.GetProductByNameAsync(sku, null, null, true, ct);
        }
        catch (OperationCanceledException ex)
        {
            Log.Error($"Operation cancelled: {ex.Message}");
            return null;
        }
        catch (Exception ex)
        {
            Log.Error($"graphQl: Error occurred making request. {ex.Message}");
            return null;
        }

        if (searchedProductsResponse is not null && searchedProductsResponse.StockEnquiryProducts.Any())
        {
            productFromBc = searchedProductsResponse.StockEnquiryProducts
                .Where(p => !string.IsNullOrEmpty(p.Sku) && p.Sku.Equals(sku)).FirstOrDefault();
        }

        if (productFromBc is null)
        {
            List<StockEnquiryOldSpModel>? oldStockEnquiryResults = _oldStockEnquiryService is null ?
            null : await _oldStockEnquiryService.QueryOldStockEnquiry(sku!, ct);

            StockEnquiryOldSpModel? productFromOldSp = null;

            if (oldStockEnquiryResults is not null && oldStockEnquiryResults.Any())
            {
                productFromOldSp = oldStockEnquiryResults?
                    .Where(p => !string.IsNullOrEmpty(p.SKU) && p.SKU.Equals(sku)).FirstOrDefault();
            }

            if (productFromOldSp is not null)
            {
                result = OldStockEnquiryService.MapOldToDto(productFromOldSp);
            }
        }
        else
        {
            result = productFromBc;
        }

        return result;
    }
}
