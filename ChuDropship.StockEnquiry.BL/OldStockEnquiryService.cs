using ChuDropship.SqlDataAccess;
using Shared.Model.DTOs.StockEnquiry;
using Shared.Model.SSMS.StockEnquiry;

namespace ChuDropship.StockEnquiry.BL;

public interface IOldStockEnquiryService
{
    ValueTask<List<StockEnquiryOldSpModel>> QueryOldStockEnquiry(string userSearch, CancellationToken ct);

    List<StockEnquiryProductSearchDto> MergeOldStockEnquiryResults(
        List<StockEnquiryProductSearchDto> newResults, 
        List<StockEnquiryOldSpModel>? oldResults);
}

public class OldStockEnquiryService : IOldStockEnquiryService
{
    private readonly IWebdbclusterSqlDataAccessClient _webdbclusterSqlDataAccessClient;

    public OldStockEnquiryService(IWebdbclusterSqlDataAccessClient webdbclusterSqlDataAccessClient)
    {
        _webdbclusterSqlDataAccessClient = webdbclusterSqlDataAccessClient;
    }

    public async ValueTask<List<StockEnquiryOldSpModel>> QueryOldStockEnquiry(string userSearch, CancellationToken ct)
    {
        List<StockEnquiryOldSpModel> result = new();

        string[] searchWords = userSearch.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in searchWords)
        {
            var resultsForKeyWord = await _webdbclusterSqlDataAccessClient.QueryOldStockEnquiryAsync(word, ct);
            result.AddRange(resultsForKeyWord);
        }

        result = result
        .Where(item =>
            searchWords.All(word => item.SearchKeyWords?.Contains(word, StringComparison.OrdinalIgnoreCase) == true) &&
            !string.IsNullOrEmpty(item.SKU) && item.SKU.Length == 11)
        .GroupBy(item => item.SKU)
        .Select(group => group.First())
        .ToList();

        return result;
    }

    public List<StockEnquiryProductSearchDto> MergeOldStockEnquiryResults(List<StockEnquiryProductSearchDto> newResults, List<StockEnquiryOldSpModel>? oldResults)
    {
        if (oldResults is null || !oldResults.Any())
        {
            return newResults;
        }

        HashSet<string?> newSkuSet = newResults.Select(item => item.Sku).ToHashSet();

        var filteredAndMapped = oldResults
            .Where(oldItem => !newSkuSet.Contains(oldItem.SKU))
            .Select(oldItem => MapOldToDto(oldItem));

        return newResults.Concat(filteredAndMapped).ToList();
    }

    public static StockEnquiryProductSearchDto MapOldToDto(StockEnquiryOldSpModel oldItem)
    {
        List<string?> images = new() 
        {
            String.Format("https://ChuDropship.imgix.net/product/{0}.jpg?w=120", oldItem.SKU[..8])
        };

        return new StockEnquiryProductSearchDto
        {
            Images = images,
            Sku = oldItem.SKU,
            Barcode = oldItem.Barcode,
            Gender = oldItem.Gender,
            Name = oldItem.Description,
            Colour = oldItem.Colour,
            Size = oldItem.Size,
            InStock = oldItem.Free > 0,
            Stock = oldItem.Free
        };
    }
}
