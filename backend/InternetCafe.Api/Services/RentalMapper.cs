using InternetCafe.Api.DTOs;
using InternetCafe.Api.Models;

namespace InternetCafe.Api.Services;

/// <summary>Kiralama modelini, o anki süre ve ücretle birlikte API yanıtına çevirir.</summary>
public static class RentalMapper
{
    public static RentalDto ToDto(Rental rental, DateTime utcNow)
    {
        bool isRunning = rental.Status == RentalStatus.Active || rental.Status == RentalStatus.Paused;

        long elapsedMilliseconds;
        long billableSeconds;
        decimal liveAmount;

        if (isRunning)
        {
            TimeSpan billableTime = RentalCalculator.CalculateBillableTime(rental.StartedAt, utcNow, rental.Pauses);
            elapsedMilliseconds = (long)billableTime.TotalMilliseconds;
            billableSeconds = elapsedMilliseconds / 1000;
            liveAmount = RentalCalculator.CalculateLiveAmount(rental.HourlyRate, billableSeconds);
        }
        else
        {
            // Biten kiralamada yeniden hesap yapılmaz, kayıtlı kesin değerler kullanılır.
            billableSeconds = rental.BillableSeconds ?? 0;
            elapsedMilliseconds = billableSeconds * 1000;
            liveAmount = rental.TotalAmount ?? 0;
        }

        return new RentalDto
        {
            Id = rental.Id,
            ComputerId = rental.ComputerId,
            ComputerName = rental.ComputerName,
            ComputerArchived = rental.ComputerArchived,
            CustomerId = rental.CustomerId,
            CustomerName = rental.CustomerName,
            CustomerArchived = rental.CustomerArchived,
            SalonId = rental.SalonId,
            SalonName = rental.SalonName,
            SalonPort = rental.SalonPort,
            SalonArchived = rental.SalonArchived,
            HourlyRate = rental.HourlyRate,
            Status = rental.Status,
            PaymentStatus = rental.PaymentStatus,
            StartedAt = rental.StartedAt,
            EndedAt = rental.EndedAt,
            ElapsedMilliseconds = elapsedMilliseconds,
            BillableSeconds = billableSeconds,
            LiveAmount = liveAmount,
            TotalAmount = rental.TotalAmount,
            IsLocked = rental.IsLocked,
            LastRestartedAt = rental.LastRestartedAt,
            Pauses = rental.Pauses.Select(ToPauseDto).ToList()
        };
    }

    private static RentalPauseDto ToPauseDto(RentalPause pause)
    {
        return new RentalPauseDto { PausedAt = pause.PausedAt, ResumedAt = pause.ResumedAt };
    }
}
