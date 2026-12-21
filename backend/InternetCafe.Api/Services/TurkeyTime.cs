namespace InternetCafe.Api.Services;

/// <summary>Veritabanındaki UTC zaman ile Türkiye takvim günleri arasında dönüşüm yapar.</summary>
public static class TurkeyTime
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

    public static DateOnly GetToday(DateTime utcNow)
    {
        DateTime localNow = TimeZoneInfo.ConvertTimeFromUtc(utcNow, Zone);
        return DateOnly.FromDateTime(localNow);
    }

    /// <summary>Verilen günün Türkiye'de başladığı anı UTC olarak döndürür.</summary>
    public static DateTime GetStartOfDayUtc(DateOnly day)
    {
        DateTime localMidnight = day.ToDateTime(TimeOnly.MinValue);
        return TimeZoneInfo.ConvertTimeToUtc(localMidnight, Zone);
    }
}
