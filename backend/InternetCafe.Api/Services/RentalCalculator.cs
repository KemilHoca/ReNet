using InternetCafe.Api.Models;

namespace InternetCafe.Api.Services;

/// <summary>
/// Süre ve ücret hesabının tek kaynağı. Veritabanı veya saat okumaz; bu yüzden kolay test edilir.
/// </summary>
public static class RentalCalculator
{
    private const int SecondsPerHour = 3600;

    /// <summary>Tutarlar virgülden sonra 6 basamakla saklanır; kuruşa yuvarlama yapılmaz.</summary>
    private const int AmountDecimals = 6;

    /// <summary>Başlangıç ile bitiş arasındaki süreden duraklatmaları çıkarır.</summary>
    public static TimeSpan CalculateBillableTime(DateTime startedAt, DateTime endedAt, List<RentalPause> pauses)
    {
        TimeSpan billableTime = endedAt - startedAt;

        foreach (RentalPause pause in pauses)
        {
            // Devam ettirilmemiş duraklatma bitiş anına kadar sürer.
            DateTime pauseEnd = pause.ResumedAt ?? endedAt;

            if (pauseEnd > pause.PausedAt)
            {
                billableTime -= pauseEnd - pause.PausedAt;
            }
        }

        return billableTime < TimeSpan.Zero ? TimeSpan.Zero : billableTime;
    }

    /// <summary>Tamamlanmış saniye sayısı. Dakikaya veya saate yuvarlanmaz.</summary>
    public static long CalculateBillableSeconds(DateTime startedAt, DateTime endedAt, List<RentalPause> pauses)
    {
        TimeSpan billableTime = CalculateBillableTime(startedAt, endedAt, pauses);
        return billableTime.Ticks / TimeSpan.TicksPerSecond;
    }

    /// <summary>Ücret = Saatlik ücret × saniye / 3600</summary>
    public static decimal CalculateAmount(decimal hourlyRate, long billableSeconds)
    {
        decimal amount = hourlyRate * billableSeconds / SecondsPerHour;
        return Math.Round(amount, AmountDecimals, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Ekrandaki anlık ücret: yalnızca tamamlanan dakikaları sayar, bu yüzden dakikada bir değişir.
    /// Ödemede kullanılmaz; ödeme her zaman CalculateAmount ile saniyelere göre yapılır.
    /// </summary>
    public static decimal CalculateLiveAmount(decimal hourlyRate, long billableSeconds)
    {
        long completedMinutes = billableSeconds / 60;
        return CalculateAmount(hourlyRate, completedMinutes * 60);
    }
}
