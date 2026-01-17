using ChuDropship.Client.BigCommerce.StockEnquiry;
using Serilog;
using Shared.Model.BigCommerce.StockEnquiry;
using Shared.Model.Core;
using Shared.Model.DTOs.StockEnquiry;
using Shared.Model.GraphQL;
using Shared.Model.GraphQL.StockEnquiry;
using Shared.StateContainers.StockEnquiry;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks.Dataflow;

namespace ChuDropship.Client.BigCommerce.GraphQL;

public interface IGraphQlClient
{
    ValueTask<StockEnquiryGraphQlResponseDto?> GetProductByNameAsync(
        string productSearchQuery, 
        string? branchCode, 
        string? ipAddress, 
        bool skuQuery, 
        CancellationToken ct);
}

public sealed class GraphQlClient : IGraphQlClient
{
    private readonly IGraphQlBearerTokenService _tokenService;
    private readonly HttpClient _httpClient;
    private readonly IBigCommerceHttpClient _bigCommerceClient;
    private readonly IInventoryClient _inventoryClient;

    private readonly string TokenUri = "v3/storefront/api-token";

    private readonly Stopwatch Stopwatch = new();

    public GraphQlClient(
        IGraphQlBearerTokenService tokenService,
        HttpClient httpClient,
        IBigCommerceHttpClient bigCommerceClient,
        IInventoryClient inventoryClient)
    {
        _tokenService = tokenService;
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders
            .Accept
            .Add(new MediaTypeWithQualityHeaderValue("application/json"));

        _bigCommerceClient = bigCommerceClient;
        _inventoryClient = inventoryClient;
    }

    public async ValueTask<StockEnquiryGraphQlResponseDto?> GetProductByNameAsync(string productSearchQuery, string? userInfo, string? ipAddress, bool skuQuery, CancellationToken ct)
    {
        Stopwatch.Start();

        var allProducts = new List<Edge?>();

        HttpResponseMessage? response = null;
        string payloadJson;

        string sortType = skuQuery ? "A_TO_Z" : "RELEVANCE";
        var currentPage = "";
        bool hasNextPage = true;

        while (hasNextPage)
        {
            var query = $@"
                query {{
                    site {{
                        search {{
                            searchProducts(filters: {{ 
                                                searchTerm: ""{productSearchQuery}"" 
                                            }}, 
                                            sort: {sortType}) {{
                                products(first: 50, after: ""{currentPage}"") {{                            
                                    edges {{
                                        node {{
                                            name
                                            upc
                                            variants (first: 50) {{
                                                edges {{
                                                    node {{
                                                        sku
                                                        upc
                                                        options {{
                                                            edges {{
                                                                node {{
                                                                    displayName
                                                                    values {{
                                                                        edges {{
                                                                            node {{
                                                                                label
                                                                            }}
                                                                        }}
                                                                    }}
                                                                }}
                                                            }}
                                                        }}
                                                        productOptions {{
                                                            edges {{
                                                                node {{
                                                                    entityId
                                                                    displayName
                                                                }}
                                                                cursor
                                                            }}
                                                        }}
                                                        inventory {{
                                                            isInStock
                                                        }}
                                                    }}
                                                }}
                                            }}
                                            customFields {{
                                                edges {{
                                                    node {{
                                                        name
                                                        value
                                                    }}
                                                    cursor
                                                }}
                                            }}
                                            prices {{
                                                price {{
                                                    ...MoneyFields
                                                }}
                                                priceRange {{
                                                  min {{
                                                    ...MoneyFields
                                                  }}
                                                  max {{
                                                    ...MoneyFields
                                                  }}
                                                }}
                                                salePrice {{
                                                  ...MoneyFields
                                                }}
                                                retailPrice {{
                                                  ...MoneyFields
                                                }}
                                                saved {{
                                                  ...MoneyFields
                                                }}
                                            }}
                                            images {{
                                                edges {{
                                                    node {{
                                                        ...ImageFields
                                                    }}
                                                }}
                                            }}
                                            defaultImage {{
                                                urlOriginal
                                            }}
                                        }}
                                        cursor
                                    }}
                                    pageInfo {{
                                        hasNextPage
                                        hasPreviousPage
                                        startCursor
                                        endCursor
                                    }}
                                }}
                            }}
                        }}
                    }}
                }}
                fragment ImageFields on Image {{
                    url(width: 240)
                }}
                fragment MoneyFields on Money {{
                  value
                  currencyCode
                }}
            ";

            var payload = new
            {
                query
            };

            payloadJson = JsonSerializer.Serialize(payload);

            var request = new HttpRequestMessage(HttpMethod.Post, "");
            request.Headers.Add("Authorization", $"Bearer {_tokenService.GetToken()}");
            request.Content = new StringContent(payloadJson, Encoding.UTF8, "application/json");

            try
            {
                response = await _httpClient.SendAsync(request, ct);
            }
            catch (OperationCanceledException ex)
            {
                Log.Error($"Operation cancelled: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Log.Error($"graphQl: Error occurred making request. {ex.Message}");
            }

            RootProductObjectResponse? result = null;

            if (response is null)
            {
                Log.Error($"http request returned null from {nameof(GraphQlClient)}");
                throw new Exception("The HTTP response is null.");
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized) // Get new token
            {
                try
                {
                    var expirationTime = DateTime.UtcNow.AddDays(7);

                    var tokenRequestBody = new GraphQlTokenParamBody()
                    {
                        AllowedCorsOrigins = new[] { "http://localhost:7217" },
                        ChannelId = 1,
                        ExpiresAt = (int)((DateTimeOffset)expirationTime).ToUnixTimeSeconds()
                    };

                    if (!string.IsNullOrEmpty(userInfo))
                    {
                        Log.Information($"GraphQl info: {userInfo} about to request for new bearer token");
                    }
                    else
                    {
                        Log.Information("GraphQl info: About to request for new bearer token");
                    }

                    var requestNewTokenResponse = await RequestTokenAsync(tokenRequestBody, ct);
                    _tokenService.SetToken(requestNewTokenResponse ?? "");

                    request = new HttpRequestMessage(HttpMethod.Post, "");

                    request.Headers.Add("Authorization", $"Bearer {_tokenService.GetToken()}");
                    request.Content = new StringContent(payloadJson, Encoding.UTF8, "application/json");

                    response = await _httpClient.SendAsync(request, ct);
                }
                catch (Exception ex)
                {
                    Log.Error($"GraphQl: Error occurred making request for Bearer Token. {ex.Message}");
                    return null;
                }
            }

            if (response!.IsSuccessStatusCode)
            {
                string jsonStringFromResponse = await response.Content.ReadAsStringAsync(ct);

                if (!string.IsNullOrWhiteSpace(jsonStringFromResponse))
                {
                    try
                    {
                        result = JsonSerializer.Deserialize<RootProductObjectResponse>(jsonStringFromResponse, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Error occurred: {ex.Message}");
                    }

                }
            }
            else
            {
                Log.Warning($"Error occurred at: {nameof(GraphQlClient)}");
                return null;
            }

            var productEdges = result?.Data?.Site?.Search?.SearchProducts?.Products?.ProductEdges;
            if (productEdges is not null)
            {
                allProducts.AddRange(productEdges.Select(edge => edge));
            }

            hasNextPage = result?.Data?.Site?.Search?.SearchProducts?.Products?.ProductPageInfo?.HasNextPage ?? false;
            currentPage = result?.Data?.Site?.Search?.SearchProducts?.Products?.ProductPageInfo?.EndCursor ?? "";
        }

        List<StockEnquiryProductSearchDto> stockEnquiryProducts = new();
        List<string>? skus = new();

        foreach (var product in allProducts)
        {
            var variants = product?.EdgeNode?.Variants?.VariantEdges;
            var customFields = product?.EdgeNode?.CustomFields?.CustomFieldEdges;
            var price = TryGetPrice(product);
            var imageUrlOriginal = product?.EdgeNode?.DefaultImage?.UrlOriginal;
            var productName = product?.ProductName;
            var productLevelBarcode = product?.EdgeNode?.Upc;

            var images = product?.EdgeNode?.Images?.ImagesNodes?
                .Select(i => i?.EdgeNode?.Url)
                .Where(url => url is not null)
                .ToList();

            if (variants is not null && variants.Any() && customFields is not null)
            {
                foreach (var variant in variants)
                {
                    var sku = variant!.VariantNode?.Sku;
                    var barcodeVariantLevel = variant!.VariantNode?.Upc;

                    if (sku is null || sku.Length != 11)
                    {
                        continue;
                    }

                    skus.Add(sku);

                    var size = TryGetVariantSize(variant, "size");
                    var waist = TryGetVariantSize(variant, "waist");
                    var length = TryGetVariantSize(variant, "length");
                    var generalSize = TryGetVariantSizeWithContains(variant, "size"); // anything with 'size'

                    var sizeOverall = CreateSizeOverall(size, waist, length, generalSize);

                    var inStock = variant!.VariantNode?.VariantInventory?.IsInStock;

                    var seoName = customFields
                        .FirstOrDefault(cf => cf?.CustomFieldNode?.Name == "SEO Name")?.CustomFieldNode?.Value;

                    var chuName = customFields
                        .FirstOrDefault(cf => cf?.CustomFieldNode?.Name == "Chu Name")?.CustomFieldNode?.Value;

                    var gender = customFields
                        .FirstOrDefault(cf => cf?.CustomFieldNode?.Name == "Gender")?.CustomFieldNode?.Value;

                    if (string.IsNullOrEmpty(sizeOverall))
                    {
                        if (!string.IsNullOrEmpty(seoName))
                        {
                            sizeOverall = TryGetProductSizeFromName(seoName);
                        }
                        if (string.IsNullOrEmpty(sizeOverall) && !string.IsNullOrEmpty(chuName))
                        {
                            sizeOverall = TryGetProductSizeFromName(chuName);
                        }
                        if (string.IsNullOrEmpty(sizeOverall) && !string.IsNullOrEmpty(productName))
                        {
                            sizeOverall = TryGetProductSizeFromName(productName);
                        }
                    }

                    var barcode = barcodeVariantLevel ?? productLevelBarcode ?? "N/A";

                    var productDto = new StockEnquiryProductSearchDto
                    {
                        Images = images ?? new List<string?>(),
                        UrlOriginal = imageUrlOriginal ?? "",
                        Sku = sku ?? "N/A",
                        Barcode = barcode,
                        Name = !string.IsNullOrEmpty(productName) ? productName : !string.IsNullOrEmpty(chuName) ? chuName : !string.IsNullOrEmpty(seoName) ? seoName : "N/A",
                        Price = price.HasValue ? $"�{price}" : "N/A",
                        Gender = gender ?? "N/A",
                        Colour = customFields.FirstOrDefault(cf => cf?.CustomFieldNode?.Name == "Colour Name")?.CustomFieldNode?.Value ?? "N/A",
                        Size = !string.IsNullOrEmpty(sizeOverall) ? sizeOverall : "N/A",
                        InStock = inStock ?? false
                    };

                    stockEnquiryProducts.Add(productDto);
                }
            }
        }

        var stockPerItemResponse = await GetInventoryAtLocationAsyncBatched(1, ct, skus, 100);

        foreach (var stockEnquiryProduct in stockEnquiryProducts)
        {
            var match = stockPerItemResponse!
                .FirstOrDefault(response => response.Identity.Sku == stockEnquiryProduct.Sku);

            if (match is not null)
            {
                stockEnquiryProduct.Stock = match.AvailableToSell;
            }
            else
            {
                stockEnquiryProduct.Stock = 0;
            }
        }

        var loadTime = Stopwatch.ElapsedMilliseconds;

        Stopwatch.Stop();
        Stopwatch.Reset();

        return new()
        {
            ProductSearchQuery = productSearchQuery,
            ResultsCount = stockEnquiryProducts.Count,
            LoadTime = loadTime,
            StockEnquiryProducts = stockEnquiryProducts
        };
    }

    private static string? TryGetVariantSize(VariantEdge variant, string sizeType)
    {
        return variant?.VariantNode?.Options?.OptionEdges?
            .FirstOrDefault(o => String.Equals(o?.OptionNode?.DisplayName, sizeType, StringComparison.OrdinalIgnoreCase))?
            .OptionNode?.OptionNodeValues?.OptionNodeValuesEdgeList?
            .FirstOrDefault()?.EdgeNode?.Label;
    }

    private static string? TryGetVariantSizeWithContains(VariantEdge variant, string sizeType)
    {
        return variant?.VariantNode?.Options?.OptionEdges?
            .FirstOrDefault(o => o?.OptionNode?.DisplayName?.Contains(sizeType, StringComparison.OrdinalIgnoreCase) == true)?
            .OptionNode?.OptionNodeValues?.OptionNodeValuesEdgeList?
            .FirstOrDefault()?.EdgeNode?.Label;
    }

    private static string? CreateSizeOverall(string? size, string? waist, string? length, string? generalSize)
    {
        if (size is null && waist is null && length is null && generalSize is null)
        {
            return null;
        }

        var parts = new List<string>();

        if (!string.IsNullOrEmpty(size))
        {
            parts.Add(size);
        }

        if (!string.IsNullOrEmpty(waist))
        {
            parts.Add(waist);
        }

        if (!string.IsNullOrEmpty(length))
        {
            parts.Add(length);
        }

        if (!parts.Any() && !string.IsNullOrEmpty(generalSize))
        {
            parts.Add(generalSize);
        }

        return string.Join(" ", parts);
    }

    private static string? TryGetProductSizeFromName(string productName)
    {
        // avoid using regex - slow
        string[] words = productName.Split(' ');

        foreach (string word in words)
        {
            if (word.Length >= 3 && char.IsDigit(word[0]) && char.IsLetter(word[^1]))
            {
                string digits = "";
                int i = 0;
                while (i < word.Length && (char.IsDigit(word[i]) || word[i] == '.'))
                {
                    digits += word[i];
                    i++;
                }

                if (digits.Length >= 2 && digits.Length <= 4)
                {
                    string result = digits + word[i];
                    return result;
                }
            }
        }
        return null; // No match found - table will show as N/A
    }

    private static decimal? TryGetPrice(Edge? product)
    {
        var price = product?.EdgeNode?.Prices?.Price?.Value;

        if (price.HasValue)
        {
            return price;
        }
        else
        {
            return product?.EdgeNode?.Prices?.SalePrice?.Value;
        }
    }

    private async ValueTask<List<InventoryResponse>?> GetInventoryAtLocationAsyncBatched(int locationId, CancellationToken ct, List<string>? skus = null, int batchSize = 100)
    {
        if (skus is null || skus.Count == 0)
        {
            return null;
        }

        var bufferBlock = new BufferBlock<List<InventoryResponse>>();

        await Parallel.ForEachAsync(
            GetSkuBatches(skus, batchSize, ct),
            async (batch, token) =>
            {
                var result = await _inventoryClient.GetInventoryAtLocationAsync(ct, locationId, skus: batch);

                await bufferBlock!.SendAsync(result, ct);
            });

        bufferBlock.Complete();

        var results = new List<InventoryResponse>();

        while (await bufferBlock.OutputAvailableAsync(ct))
        {
            var result = await bufferBlock.ReceiveAsync(ct);
            if (result is not null)
            {
                results.AddRange(result);
            }
        }

        return results;
    }

    private static IEnumerable<List<string>> GetSkuBatches(List<string> skus, int batchSize, CancellationToken ct)
    {
        var totalSkus = skus.Count;
        var batchCount = (totalSkus + batchSize - 1) / batchSize;

        for (int i = 0; i < batchCount; i++)
        {
            ct.ThrowIfCancellationRequested();

            List<string> batch = skus.Skip(i * batchSize).Take(batchSize).ToList();
            yield return batch;
        }
    }

    private async ValueTask<string?> RequestTokenAsync(
        GraphQlTokenParamBody tokenRequestBody,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested || tokenRequestBody is null) return null;

        ResponseCreate<GraphQlBcToken>? bcResponse =
            await _bigCommerceClient.InvokeAsync<ResponseCreate<GraphQlBcToken>>(
                HttpMethod.Post,
                TokenUri,
                cancellationToken,
                postData: tokenRequestBody);

        string result = "";

        if (bcResponse is not null && bcResponse.Data.Token is not null)
        {
            result = bcResponse.Data.Token;
        }

        return result;
    }
}