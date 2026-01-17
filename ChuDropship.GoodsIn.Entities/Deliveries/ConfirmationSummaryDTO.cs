

namespace ChuDropship.GoodsIn.Entities.Deliveries;

public class ConfirmationSummaryDTO
{
    public DespatchHeader? Header;
    public IEnumerable<DespatchLineDto>? Lines;
    public int Missing { get; private set; } = -2;
    public List<string> MissingLines { get; set; } = new List<string>();
    public int Differences { get; private set; } = -2;
    public List<KeyValuePair<string, int>> DifferentLines { get; set; } = new List<KeyValuePair<string, int>>();
    public int Expected { get; private set; } = -2;

    public int TotalExpectedItems { get; set; } = 0;
    public int TotalConfirmedItems { get; set; } = 0;
    public decimal? TotalExpectedValue { get; set; }
    public decimal? TotalConfirmedValue { get; set; }

    public ConfirmationSummaryDTO(DespatchHeader header, IEnumerable<DespatchLineDto> lines)
    {
        Header = header;
        Lines = lines ?? Enumerable.Empty<DespatchLineDto>();

        Run();
    }

    public ConfirmationSummary Data => new ConfirmationSummary()
    {
        BranchGoodsInHeaderId = Header?.Id,
        TotalExpectedQty = TotalExpectedItems,
        TotalConfirmedQty = TotalConfirmedItems,
        TotalExpectedCost = TotalExpectedValue,
        TotalConfirmedCost = TotalConfirmedValue
    };

    public void RunOriginal()
    {
        if (Missing != -2 && Differences != -2 && Expected != -2) return;

        Missing = Lines!.Count(o => (o.DespatchLine!.QtyConfirmed ?? 0) == 0 && o.DespatchLine!.QtyDelivered > 0);
        MissingLines = Lines!.Where(o => (o.DespatchLine!.QtyConfirmed ?? 0) == 0 && o.DespatchLine!.QtyDelivered > 0).Select(p => p.Product!.ProductName)
            .ToList();

        Differences = Lines!.Count(o =>
            (o.DespatchLine!.QtyConfirmed ?? 0) > 0 && o.DespatchLine.QtyConfirmed != o.DespatchLine.QtyDelivered);
        DifferentLines = Lines!
            .Where(o => (o.DespatchLine!.QtyConfirmed ?? 0) > 0 &&
                        o.DespatchLine.QtyConfirmed != o.DespatchLine.QtyDelivered)
            .Select(p =>
            {
                int.TryParse(p.DespatchLine!.QtyConfirmed - p.DespatchLine.QtyDelivered + "", out int diff);

                return new KeyValuePair<string, int>(p.Product?.ProductName ?? "", diff);
            })
            .ToList();

        Expected = Lines!
            .Where(o => o.DespatchLine!.QtyDelivered > 0)
            .Sum(o => Math.Min(o.DespatchLine!.QtyConfirmed ?? 0, o.DespatchLine!.QtyDelivered ?? 0));

        CalculateTotalsOriginal();
    }

    private void CalculateTotalsOriginal()
    {
        TotalExpectedItems = Lines!.Sum(d => d.DespatchLine?.QtyDelivered ?? 0);
        TotalConfirmedItems = Lines!.Sum(d => d.DespatchLine?.QtyConfirmed ?? 0);

        List<double> expectedCalcItems = Lines!.Select(d =>
        {
            if (double.TryParse(d.Product!.Price!.Value * d.DespatchLine!.QtyDelivered!.Value + "", out double res))
            {
                return res;
            }

            return 0;
        }).ToList();

        if (decimal.TryParse(expectedCalcItems.Sum(d => d) + "", out decimal expectedValue))
        {
            TotalExpectedValue = expectedValue;
        }

        List<double> confirmedCalcItems = Lines!.Select(d => d.Product!.Price * d.DespatchLine!.QtyConfirmed ?? 0).ToList();

        if (decimal.TryParse(confirmedCalcItems.Sum(d => d) + "", out decimal confirmedValue))
        {
            TotalConfirmedValue = confirmedValue;
        }
    }

    //new
    public void Run()
    {
        if (Missing != -2 && Differences != -2 && Expected != -2) return;
        CalculateMissing();
        CalculateDifferences();

        Expected = Lines!
            .Where(o => o.DespatchLine!.QtyDelivered > 0)
            .Sum(o => Math.Min(o.DespatchLine!.QtyConfirmed ?? 0, o.DespatchLine!.QtyDelivered ?? 0));

        CalculateTotals();
    }

    private void CalculateMissing()
    {
        Missing = Lines!
            .Sum(o => Math.Max((o.DespatchLine!.QtyDelivered ?? 0) - (o.DespatchLine!.QtyConfirmed ?? 0), 0));

        MissingLines = Lines!
            .Where(o => (o.DespatchLine!.QtyConfirmed ?? 0) == 0 && o.DespatchLine!.QtyDelivered > 0)
            .Select(p => p.Product?.ProductName ?? "Unknown")
            .ToList();
    }

    private void CalculateDifferences()
    {
        Differences = Lines!
            .Count(o => (o.DespatchLine!.QtyConfirmed ?? 0) > 0 && o.DespatchLine.QtyConfirmed != o.DespatchLine.QtyDelivered);
        DifferentLines = Lines!
            .Where(o => (o.DespatchLine!.QtyConfirmed ?? 0) > 0 &&
                        o.DespatchLine.QtyConfirmed != o.DespatchLine.QtyDelivered)
            .Select(p =>
            {
                int.TryParse(p.DespatchLine!.QtyConfirmed - p.DespatchLine.QtyDelivered + "", out int diff);
                return new KeyValuePair<string, int>(p.Product?.ProductName ?? "", diff);
            })
            .ToList();
    }

    private void CalculateTotals()
    {
        try
        {
            TotalExpectedItems = Lines!.Sum(d => d.DespatchLine?.QtyDelivered ?? 0);
            TotalConfirmedItems = Lines!.Sum(d => d.DespatchLine?.QtyConfirmed ?? 0);

            List<double> expectedCalcItems = Lines!
                .Select(d =>
                {
                    if (double.TryParse(d.Product?.Price * d.DespatchLine!.QtyDelivered!.Value + "", out double res))
                    {
                        return res;
                    }

                    return 0;
                })
                .ToList();

            if (decimal.TryParse(expectedCalcItems.Sum(d => d) + "", out decimal expectedValue))
            {
                TotalExpectedValue = expectedValue;
            }

            List<double> confirmedCalcItems = Lines!
                .Select(d => d.Product!.Price * d.DespatchLine!.QtyConfirmed ?? 0)
                .ToList();

            if (decimal.TryParse(confirmedCalcItems.Sum(d => d) + "", out decimal confirmedValue))
            {
                TotalConfirmedValue = confirmedValue;
            }
        }
        catch
        {

        }
    }
}
