using InternetCafe.Api.DTOs;
using InternetCafe.Api.Models;
using InternetCafe.Api.Services;

namespace InternetCafe.Tests;

public class RentalMapperTests
{
    private static readonly DateTime Start = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ActiveRental_ShowsLiveValuesAndNoFinalAmount()
    {
        Rental rental = new Rental { Status = RentalStatus.Active, HourlyRate = 60, StartedAt = Start };

        RentalDto dto = RentalMapper.ToDto(rental, Start.AddSeconds(630));

        Assert.Equal(630, dto.BillableSeconds);
        Assert.Equal(10m, dto.LiveAmount);
        Assert.Null(dto.TotalAmount);
    }

    [Fact]
    public void FinishedRental_UsesStoredValuesAndIgnoresClock()
    {
        Rental rental = new Rental
        {
            Status = RentalStatus.Completed,
            HourlyRate = 60,
            StartedAt = Start,
            EndedAt = Start.AddSeconds(630),
            BillableSeconds = 630,
            TotalAmount = 10.5m
        };

        RentalDto dto = RentalMapper.ToDto(rental, Start.AddDays(3));

        Assert.Equal(630, dto.BillableSeconds);
        Assert.Equal(10.5m, dto.TotalAmount);
    }
}
