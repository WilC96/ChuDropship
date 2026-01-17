using Shared.Model.DTOs.StockEnquiry;

namespace ChuDropship.StockEnquiry.BL;

public interface IStockEnquiryProductComparer : IComparer<StockEnquiryProductSearchDto>
{
    void Initialize(IEnumerable<StockEnquiryProductSearchDto> allProducts);
}

public class StockEnquiryProductComparer : IStockEnquiryProductComparer
{
    private Dictionary<string, List<StockEnquiryProductSearchDto>> ProductsGroupedByStyleColour = default!;

    public void Initialize(IEnumerable<StockEnquiryProductSearchDto> allProducts)
    {
        ProductsGroupedByStyleColour = allProducts
            .Where(item => !string.IsNullOrEmpty(item.Sku) && item.Sku.Length >= 8)
            .GroupBy(item => item.Sku![..8])
            .ToDictionary(group => group.Key, group => group.ToList());
    }

    public int Compare(StockEnquiryProductSearchDto a, StockEnquiryProductSearchDto b)
    {
        string skuPrefix1 = a.Sku![..8];
        string skuPrefix2 = b.Sku![..8];

        if (!ProductsGroupedByStyleColour.TryGetValue(skuPrefix1, out var group1))
        {
            group1 = new List<StockEnquiryProductSearchDto>();
            ProductsGroupedByStyleColour[skuPrefix1] = group1;
        }

        if (!ProductsGroupedByStyleColour.TryGetValue(skuPrefix2, out var group2))
        {
            group2 = new List<StockEnquiryProductSearchDto>();
            ProductsGroupedByStyleColour[skuPrefix2] = group2;
        }

        int stockSum1 = CalculateStockSum(group1);
        int stockSum2 = CalculateStockSum(group2);

        int stockComparison = stockSum2.CompareTo(stockSum1);

        if (stockComparison == 0)
        {
            return skuPrefix1.CompareTo(skuPrefix2);
        }

        return stockComparison;
    }

    private static int CalculateStockSum(List<StockEnquiryProductSearchDto> items) => items.Sum(item => item.Stock ?? 0);
}
