using Shared.Model.BigCommerce.OpeningTimes;

namespace ChuDropship.OpeningTimes.BL.Helpers;

public static class OpeningTimesTestData
{
    private static DailyOpening GetRandomOperatingHoursForDay()
    {
        var rnd = new Random();

        return new()
        {
            Open = true,
            Opening = $"0{rnd.Next(7, 9)}:{rnd.Next(6)}{rnd.Next(6)}",
            Closing = $"{rnd.Next(2)}{rnd.Next(4)}:{rnd.Next(6)}{rnd.Next(6)}"
        };
    }

    private static DailyOpening GetSetOperatingHoursForDay()
    {
        return new()
        {
            Open = true,
            Opening = "09:00",
            Closing = "17:00"
        };
    }

    private static OperatingHours GetOperatingHours()
    {
        return new()
        {
            Monday = GetSetOperatingHoursForDay(),
            Tuesday = GetRandomOperatingHoursForDay(),
            Wednesday = GetSetOperatingHoursForDay(),
            Thursday = GetRandomOperatingHoursForDay(),
            Friday = GetSetOperatingHoursForDay(),
            Saturday = GetRandomOperatingHoursForDay(),
            Sunday = GetSetOperatingHoursForDay()
        };
    }

    public static List<string> GetSpecialHoursLabels()
    {
        return new()
        {
            "Store Closed – Temporarily",
            "New Year’s Day",
            "2nd January",
            "Good Friday",
            "Early May bank holiday",
            "Spring bank holiday",
            "Summer bank holiday",
            "St Andrew’s Day (substitute day)",
            "Christmas Day",
            "Boxing Day",
            "King's Coronation"
        };
    }

    public static OperatingHours GetOperatingHoursHomeOfficeStore()
    {
        return new()
        {
            Monday = GetSetOperatingHoursForDay(),
            Tuesday = GetSetOperatingHoursForDay(),
            Wednesday = GetSetOperatingHoursForDay(),
            Thursday = GetSetOperatingHoursForDay(),
            Friday = GetSetOperatingHoursForDay(),
            Saturday = GetSetOperatingHoursForDay(),
            Sunday = GetSetOperatingHoursForDay()
        };
    }

    public static List<Location> GetLocations()
    {
        Location l1 = new()
        {
            Label = "Aberdeen",
            OperatingHours = GetOperatingHours()
        };

        Location l2 = new()
        {
            Label = "Bakewell",
            OperatingHours = GetOperatingHours()
        };

        Location l3 = new()
        {
            Label = "Beverley",
            OperatingHours = GetOperatingHours()
        };

        Location l4 = new()
        {
            Label = "Chester",
            OperatingHours = GetOperatingHours()
        };

        Location l5 = new()
        {
            Label = "Betws-Y-Coed",
            OperatingHours = GetOperatingHours()
        };

        return new List<Location> { l1, l2, l3, l4, l5 };
    }
}
