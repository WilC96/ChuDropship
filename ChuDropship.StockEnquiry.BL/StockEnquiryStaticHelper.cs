using Shared.Model.DTOs.StockEnquiry;
using Shared.Model.InternalApi.Cygnus;
using Shared.Model.SSMS.MSBC;
using System.Text.RegularExpressions;

namespace ChuDropship.StockEnquiry.BL;

public static class StockEnquiryStaticHelper
{
    public static IEnumerable<StockEnquiryProductSearchDto> MapCygnusItemResponseToResultsList(CygnusItem item)
    {
        yield return new StockEnquiryProductSearchDto
        {
            Images = new() { "images/default_stock_enquiry_blank2.png" },
            UrlOriginal = null,
            Sku = item.AlternativeItemCode?.Replace("-", ""),
            Barcode = item.Barcode,
            Name = item.Description,
            Price = item.SellingPrice.HasValue ? $"£{item.SellingPrice}" : "N/A",
            Gender = "N/A",
            Colour = "N/A",
            Size = "N/A",
            InStock = item.StockItemLevel?.FreeStockQuantity > 0,
            Stock = item.StockItemLevel?.FreeStockQuantity > 0 ? (int?)item.StockItemLevel?.FreeStockQuantity : 0
        };
    }

    public static IEnumerable<StockEnquiryProductSearchDto> MapMsbcItemBarcodesResponseToResultsList(MsbcItemBarcodesDto item)
    {
        yield return new()
        {
            Images = new() { "images/default_stock_enquiry_blank2.png" },
            UrlOriginal = null,
            Sku = item.SKU,
            Barcode = item.Barcode,
            Name = item.Description,
            Price = "N/A",
            Gender = "N/A",
            Colour = "N/A",
            Size = "N/A",
            InStock = false,
            Stock = 0
        };
    }

    public static bool CheckIfBarcodeElevenOrThirteen(string input, out string? pattern)
    {
        string regexPattern = @"\d{11,13}";
        Match match = Regex.Match(input, regexPattern);

        if (match.Success)
        {
            pattern = match.Value;
            return true;
        }

        pattern = null;
        return false;
    }

    public static bool CheckIfBarcodeThirteenOnly(string input, out string? pattern)
    {
        string regexPattern = @"\d{13}";
        Match match = Regex.Match(input, regexPattern);

        if (match.Success)
        {
            pattern = match.Value;
            return true;
        }

        pattern = null;
        return false;
    }

    public static bool CheckIfQueryIsFullSku(string input)
    {
        if (input.Length != 11)
        {
            return false;
        }

        if (input[0] != '0')
        {
            return false;
        }

        return true;
    }

    public static bool CheckIfQueryIsPartialSku(string input)
    {
        if (input.Length >= 4 && input[0] == '0')
        {
            int digitCount = input.Count(char.IsDigit);
            int letterCount = input.Count(char.IsLetter);

            if (digitCount >= 4 || letterCount <= 1)
            {
                return true;
            }
        }

        return false;
    }

    public static string RemoveDashesAndValidate(string input)
    {
        bool shouldRemoveDashes = false;

        if (input.Length >= 11 && input.Count(char.IsDigit) >= 4 && input.StartsWith("0"))
        {
            shouldRemoveDashes = true;
        }

        if (input.Length >= 5)
        {
            if (!input[..4].Any(char.IsLetter))
            {
                shouldRemoveDashes = true;
            }
        }

        if (shouldRemoveDashes)
        {
            string result = "";

            foreach (char c in input)
            {
                if (c != '-')
                {
                    result += c;
                }
            }
            return result;
        }
        return input;
    }

    public static Dictionary<string, int> CalculateSearchRowSpans(IEnumerable<StockEnquiryProductSearchDto> products)
    {
        var imageRowSpans = new Dictionary<string, int>();

        foreach (var product in products)
        {
            var image = product.Images?.FirstOrDefault();
            if (image != null)
            {
                if (imageRowSpans.ContainsKey(image))
                {
                    imageRowSpans[image]++;
                }
                else
                {
                    imageRowSpans[image] = 1;
                }
            }
        }

        return new Dictionary<string, int>(imageRowSpans);
    }

    public static List<StockEnquiryProductSearchDto> FilterProductsBySearchType(
        StockEnquiryGraphQlResponseDto searchedProductsResponse,
        string userSearchQuery,
        bool fullSku,
        bool partialSku)
    {
        List<StockEnquiryProductSearchDto> result = new();

        if (fullSku)
        {
            result = searchedProductsResponse.StockEnquiryProducts
                .Where(item => item.Sku is not null && item.Sku.Equals(userSearchQuery, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        else if (partialSku)
        {
            result = searchedProductsResponse.StockEnquiryProducts
                .Where(item => item.Sku is not null && item.Sku.Contains(userSearchQuery, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        else
        {
            result = ReturnValidMatchesFromGraphql(searchedProductsResponse.StockEnquiryProducts, userSearchQuery);
        }

        return result;
    }

    private static List<StockEnquiryProductSearchDto> ReturnValidMatchesFromGraphql(List<StockEnquiryProductSearchDto> unfilteredResponse, string userSearch)
    {
        List<StockEnquiryProductSearchDto> result = new();

        string cleanedSearchQuery = userSearch.Replace("'", "");

        string[] searchTokens = cleanedSearchQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        result = unfilteredResponse
            .Where(product =>
                (product.Name != null && searchTokens.Any(token => product.Name.Contains(token, StringComparison.OrdinalIgnoreCase))) ||
                (product.Colour != null && searchTokens.Any(token => product.Colour.ToLower().Contains(token.ToLower(), StringComparison.OrdinalIgnoreCase))) ||
                (product.Gender != null && searchTokens.Any(token => product.Gender.ToLower().Contains(token.ToLower(), StringComparison.OrdinalIgnoreCase))) ||
                (product.Size != null && searchTokens.Any(token => product.Size.ToLower().Contains(token.ToLower(), StringComparison.OrdinalIgnoreCase)))
            )
            .Select(product => new
            {
                Product = product,
                Relevance = CalculateRelevance(product, searchTokens)
            })
            .GroupBy(result => result.Relevance)
            .Where(group => group.Key >= searchTokens.Length)
            .SelectMany(group => group.Select(result => result.Product))
            .ToList();

        return result;
    }

    private static int CalculateRelevance(StockEnquiryProductSearchDto product, string[] searchTokens)
    {
        int relevance = 0;

        if (product.Name != null)
        {
            relevance += searchTokens.Count(token => product.Name.Contains(token, StringComparison.OrdinalIgnoreCase));
        }

        if (product.Colour != null)
        {
            relevance += searchTokens.Count(token => product.Colour.Contains(token, StringComparison.OrdinalIgnoreCase));
        }

        if (product.Gender != null)
        {
            relevance += searchTokens.Count(token => product.Gender.Contains(token, StringComparison.OrdinalIgnoreCase));
        }

        if (product.Size != null)
        {
            relevance += searchTokens.Count(token => product.Size.Contains(token, StringComparison.OrdinalIgnoreCase));
        }

        return relevance;
    }
}
