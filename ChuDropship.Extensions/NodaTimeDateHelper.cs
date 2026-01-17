using NodaTime;

namespace ChuDropship.Extensions;

public static class NodaTimeDateHelper
{
    public static DateTime GetLondonEquivalentTime(DateTime? date)
    {
        if (date.HasValue == false) return DateTime.Today;

        DateTimeZone? timeZone = DateTimeZoneProviders.Tzdb.GetZoneOrNull("Europe/London");

        if (timeZone != null)
        {
            LocalDateTime localDateTime = LocalDateTime.FromDateTime(date.Value);
            ZonedDateTime zonedDateTime = localDateTime.InZoneLeniently(timeZone);
            return zonedDateTime.ToDateTimeUnspecified();
        }

        return date.Value;
    }

    public static bool IsDateOnOrAfterTodayInUK(LocalDate dateToCheck)
    {
        // Get the UK time zone
        DateTimeZone ukZone = DateTimeZoneProviders.Tzdb["Europe/London"];

        // Get the current date in UK time
        ZonedDateTime nowInUK = SystemClock.Instance.GetCurrentInstant().InZone(ukZone);
        LocalDate todayInUK = nowInUK.Date;

        // Check if dateToCheck is today or in the past
        return dateToCheck <= todayInUK;
    }
}
