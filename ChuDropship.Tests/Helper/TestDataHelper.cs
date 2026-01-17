using ChuDropship.GoodsIn.Entities.Deliveries;
using Shared.Model.BigCommerce.OpeningTimes;
using Shared.Model.Core;

namespace ChuDropship.Tests.Helper;

public static class TestDataHelper
{
    public static ResponseList<LocationMetafields> GetLocationMetafields(
        out List<LocationMetafields> locationClientResponse)
    {
        IEnumerable<LocationMetafields> data = new[]
        {
            new LocationMetafields
            {
                Id = 1,
                ResourceId = 2
            }
        };

        locationClientResponse = data.ToList();

        return new ResponseList<LocationMetafields>
        {
            Data = data
        };
    }

    public static ConfirmationSummaryDTO GetConfirmationSummary(List<(int, int?)> data)
    {
        var lines = new List<DespatchLineDto>();

        foreach (var entry in data)
        {
            lines.Add(new DespatchLineDto()
            {
                DespatchLine = new ()
                {
                    QtyDelivered = entry.Item1,
                    QtyConfirmed = entry.Item2,
                },
                Product = new ()
                {
                    Price = 1
                }
            });
        }

        return new ConfirmationSummaryDTO(new DespatchHeader(), lines);
    }

    public static List<(int, int?)> GetTupleForConfirmationSummary(List<int> deliver, List<int?> confirm)
    {
        var lines = new List<(int, int?)>();

        if (deliver.Count != confirm.Count)
        {
            throw new ArgumentException("Lists must have the same count of elements.");
        }

        for (int i = 0; i < deliver.Count; i++)
        {
            lines.Add((deliver[i], confirm[i]));
        }

        return lines;
    }
}
