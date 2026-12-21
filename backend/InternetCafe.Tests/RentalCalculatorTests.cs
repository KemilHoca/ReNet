using InternetCafe.Api.Models;
using InternetCafe.Api.Services;

namespace InternetCafe.Tests;

public class RentalCalculatorTests
{
    private static readonly DateTime Start = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    // Şartnamedeki örnek tablo (saniye cinsinden)
    [Theory]
    [InlineData(60, 60, "1")]
    [InlineData(60, 600, "10")]
    [InlineData(60, 630, "10.5")]
    [InlineData(120, 600, "20")]
    [InlineData(120, 1815, "60.5")]
    [InlineData(60, 0, "0")]
    public void CalculateAmount_ReturnsExpectedAmount(int hourlyRate, long seconds, string expected)
    {
        decimal amount = RentalCalculator.CalculateAmount(hourlyRate, seconds);

        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), amount);
    }

    [Fact]
    public void CalculateAmount_KeepsMoreThanTwoDecimals()
    {
        // 60 TL x 1 sn / 3600 = 0,016666... Kuruşa (0,02) yuvarlanmamalı.
        Assert.Equal(0.016667m, RentalCalculator.CalculateAmount(60, 1));
    }

    [Fact]
    public void BillableSeconds_WithoutPause_IsFullDuration()
    {
        long seconds = RentalCalculator.CalculateBillableSeconds(Start, Start.AddSeconds(630), new List<RentalPause>());

        Assert.Equal(630, seconds);
    }

    [Fact]
    public void BillableSeconds_AreNotRoundedUp()
    {
        long seconds = RentalCalculator.CalculateBillableSeconds(Start, Start.AddSeconds(61.9), new List<RentalPause>());

        Assert.Equal(61, seconds);
    }

    [Fact]
    public void BillableSeconds_SubtractsAllPauses()
    {
        List<RentalPause> pauses = new List<RentalPause>
        {
            new RentalPause { PausedAt = Start.AddMinutes(5), ResumedAt = Start.AddMinutes(10) },
            new RentalPause { PausedAt = Start.AddMinutes(20), ResumedAt = Start.AddMinutes(21) }
        };

        long seconds = RentalCalculator.CalculateBillableSeconds(Start, Start.AddMinutes(30), pauses);

        Assert.Equal(24 * 60, seconds);
    }

    [Fact]
    public void BillableSeconds_OpenPauseLastsUntilEnd()
    {
        List<RentalPause> pauses = new List<RentalPause>
        {
            new RentalPause { PausedAt = Start.AddMinutes(10), ResumedAt = null }
        };

        long seconds = RentalCalculator.CalculateBillableSeconds(Start, Start.AddHours(5), pauses);

        Assert.Equal(10 * 60, seconds);
    }

    [Fact]
    public void BillableSeconds_IsNeverNegative()
    {
        long seconds = RentalCalculator.CalculateBillableSeconds(Start, Start.AddSeconds(-5), new List<RentalPause>());

        Assert.Equal(0, seconds);
    }

    [Theory]
    [InlineData(59, 0)]
    [InlineData(60, 1)]
    [InlineData(119, 1)]
    [InlineData(120, 2)]
    public void LiveAmount_ChangesOncePerMinute(long seconds, int expected)
    {
        Assert.Equal(expected, RentalCalculator.CalculateLiveAmount(60, seconds));
    }
}
