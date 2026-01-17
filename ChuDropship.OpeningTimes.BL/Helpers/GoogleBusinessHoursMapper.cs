using Shared.Model.BigCommerce.OpeningTimes;

namespace ChuDropship.OpeningTimes.BL.Helpers;

public static class GoogleBusinessHoursMapper
{
    public static void HandleTimePeriodMonday(
        Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod timePeriod,
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        int index = timePeriodsList.FindIndex(x => x == timePeriod);

        var openingHours = location.OperatingHours.Monday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Monday!.Opening![3..];

        var closingHours = location.OperatingHours.Monday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Monday!.Closing![3..];

        var timePeriodItem = timePeriodsList[index];

        if (index != -1)
        {
            timePeriodItem.OpenTime.Hours = int.Parse(openingHours);
            timePeriodItem.OpenTime.Minutes = int.Parse(openingMinutes);
            timePeriodItem.CloseTime.Hours = int.Parse(closingHours);
            timePeriodItem.CloseTime.Minutes = int.Parse(closingMinutes);
        }
    }

    public static void HandleTimePeriodTuesday(
        Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod timePeriod,
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        int index = timePeriodsList.FindIndex(x => x == timePeriod);

        var openingHours = location.OperatingHours.Tuesday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Tuesday!.Opening![3..];

        var closingHours = location.OperatingHours.Tuesday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Tuesday!.Closing![3..];

        var timePeriodItem = timePeriodsList[index];

        if (index != -1)
        {
            timePeriodItem.OpenTime.Hours = int.Parse(openingHours);
            timePeriodItem.OpenTime.Minutes = int.Parse(openingMinutes);
            timePeriodItem.CloseTime.Hours = int.Parse(closingHours);
            timePeriodItem.CloseTime.Minutes = int.Parse(closingMinutes);
        }
    }

    public static void HandleTimePeriodWednesday(
        Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod timePeriod,
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        int index = timePeriodsList.FindIndex(x => x == timePeriod);

        var openingHours = location.OperatingHours.Wednesday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Wednesday!.Opening![3..];

        var closingHours = location.OperatingHours.Wednesday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Wednesday!.Closing![3..];

        var timePeriodItem = timePeriodsList[index];

        if (index != -1)
        {
            timePeriodItem.OpenTime.Hours = int.Parse(openingHours);
            timePeriodItem.OpenTime.Minutes = int.Parse(openingMinutes);
            timePeriodItem.CloseTime.Hours = int.Parse(closingHours);
            timePeriodItem.CloseTime.Minutes = int.Parse(closingMinutes);
        }
    }

    public static void HandleTimePeriodThursday(
        Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod timePeriod,
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        int index = timePeriodsList.FindIndex(x => x == timePeriod);

        var openingHours = location.OperatingHours.Thursday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Thursday!.Opening![3..];

        var closingHours = location.OperatingHours.Thursday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Thursday!.Closing![3..];

        var timePeriodItem = timePeriodsList[index];

        if (index != -1)
        {
            timePeriodItem.OpenTime.Hours = int.Parse(openingHours);
            timePeriodItem.OpenTime.Minutes = int.Parse(openingMinutes);
            timePeriodItem.CloseTime.Hours = int.Parse(closingHours);
            timePeriodItem.CloseTime.Minutes = int.Parse(closingMinutes);
        }
    }

    public static void HandleTimePeriodFriday(
        Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod timePeriod,
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        int index = timePeriodsList.FindIndex(x => x == timePeriod);

        var openingHours = location.OperatingHours.Friday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Friday!.Opening![3..];

        var closingHours = location.OperatingHours.Friday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Friday!.Closing![3..];

        var timePeriodItem = timePeriodsList[index];

        if (index != -1)
        {
            timePeriodItem.OpenTime.Hours = int.Parse(openingHours);
            timePeriodItem.OpenTime.Minutes = int.Parse(openingMinutes);
            timePeriodItem.CloseTime.Hours = int.Parse(closingHours);
            timePeriodItem.CloseTime.Minutes = int.Parse(closingMinutes);
        }
    }

    public static void HandleTimePeriodSaturday(
        Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod timePeriod,
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        int index = timePeriodsList.FindIndex(x => x == timePeriod);

        var openingHours = location.OperatingHours.Saturday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Saturday!.Opening![3..];

        var closingHours = location.OperatingHours.Saturday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Saturday!.Closing![3..];

        var timePeriodItem = timePeriodsList[index];

        if (index != -1)
        {
            timePeriodItem.OpenTime.Hours = int.Parse(openingHours);
            timePeriodItem.OpenTime.Minutes = int.Parse(openingMinutes);
            timePeriodItem.CloseTime.Hours = int.Parse(closingHours);
            timePeriodItem.CloseTime.Minutes = int.Parse(closingMinutes);
        }
    }

    public static void HandleTimePeriodSunday(
        Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod timePeriod,
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        int index = timePeriodsList.FindIndex(x => x == timePeriod);

        var openingHours = location.OperatingHours.Sunday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Sunday!.Opening![3..];

        var closingHours = location.OperatingHours.Sunday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Sunday!.Closing![3..];

        var timePeriodItem = timePeriodsList[index];

        if (index != -1)
        {
            timePeriodItem.OpenTime.Hours = int.Parse(openingHours);
            timePeriodItem.OpenTime.Minutes = int.Parse(openingMinutes);
            timePeriodItem.CloseTime.Hours = int.Parse(closingHours);
            timePeriodItem.CloseTime.Minutes = int.Parse(closingMinutes);
        }
    }


    public static void HandleNewTimePeriodMonday(
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        var openingHours = location.OperatingHours.Monday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Monday!.Opening![3..];

        var closingHours = location.OperatingHours.Monday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Monday!.Closing![3..];

        timePeriodsList.Add(new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod()
        {
            OpenDay = "MONDAY",
            CloseDay = "MONDAY",
            OpenTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(openingHours),
                Minutes = int.Parse(openingMinutes),
            },
            CloseTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(closingHours),
                Minutes = int.Parse(closingMinutes),
            }
        });
    }

    public static void HandleNewTimePeriodTuesday(
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        var openingHours = location.OperatingHours.Tuesday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Tuesday!.Opening![3..];

        var closingHours = location.OperatingHours.Tuesday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Tuesday!.Closing![3..];

        timePeriodsList.Add(new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod()
        {
            OpenDay = "TUESDAY",
            CloseDay = "TUESDAY",
            OpenTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(openingHours),
                Minutes = int.Parse(openingMinutes),
            },
            CloseTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(closingHours),
                Minutes = int.Parse(closingMinutes),
            }
        });
    }

    public static void HandleNewTimePeriodWednesday(
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        var openingHours = location.OperatingHours.Wednesday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Wednesday!.Opening![3..];

        var closingHours = location.OperatingHours.Wednesday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Wednesday!.Closing![3..];

        timePeriodsList.Add(new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod()
        {
            OpenDay = "WEDNESDAY",
            CloseDay = "WEDNESDAY",
            OpenTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(openingHours),
                Minutes = int.Parse(openingMinutes),
            },
            CloseTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(closingHours),
                Minutes = int.Parse(closingMinutes),
            }
        });
    }

    public static void HandleNewTimePeriodThursday(
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        var openingHours = location.OperatingHours.Thursday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Thursday!.Opening![3..];

        var closingHours = location.OperatingHours.Thursday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Thursday!.Closing![3..];

        timePeriodsList.Add(new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod()
        {
            OpenDay = "THURSDAY",
            CloseDay = "THURSDAY",
            OpenTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(openingHours),
                Minutes = int.Parse(openingMinutes),
            },
            CloseTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(closingHours),
                Minutes = int.Parse(closingMinutes),
            }
        });
    }

    public static void HandleNewTimePeriodFriday(
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        var openingHours = location.OperatingHours.Friday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Friday!.Opening![3..];

        var closingHours = location.OperatingHours.Friday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Friday!.Closing![3..];

        timePeriodsList.Add(new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod()
        {
            OpenDay = "FRIDAY",
            CloseDay = "FRIDAY",
            OpenTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(openingHours),
                Minutes = int.Parse(openingMinutes),
            },
            CloseTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(closingHours),
                Minutes = int.Parse(closingMinutes),
            }
        });
    }

    public static void HandleNewTimePeriodSaturday(
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        var openingHours = location.OperatingHours.Saturday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Saturday!.Opening![3..];

        var closingHours = location.OperatingHours.Saturday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Saturday!.Closing![3..];

        timePeriodsList.Add(new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod()
        {
            OpenDay = "SATURDAY",
            CloseDay = "SATURDAY",
            OpenTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(openingHours),
                Minutes = int.Parse(openingMinutes),
            },
            CloseTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(closingHours),
                Minutes = int.Parse(closingMinutes),
            }
        });
    }

    public static void HandleNewTimePeriodSunday(
        List<Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod> timePeriodsList,
        Location location)
    {
        var openingHours = location.OperatingHours.Sunday!.Opening![..^3];
        var openingMinutes = location.OperatingHours.Sunday!.Opening![3..];

        var closingHours = location.OperatingHours.Sunday!.Closing![..^3];
        var closingMinutes = location.OperatingHours.Sunday!.Closing![3..];

        timePeriodsList.Add(new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimePeriod()
        {
            OpenDay = "SUNDAY",
            CloseDay = "SUNDAY",
            OpenTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(openingHours),
                Minutes = int.Parse(openingMinutes),
            },
            CloseTime = new Google.Apis.MyBusinessBusinessInformation.v1.Data.TimeOfDay()
            {
                Hours = int.Parse(closingHours),
                Minutes = int.Parse(closingMinutes),
            }
        });
    }
}
