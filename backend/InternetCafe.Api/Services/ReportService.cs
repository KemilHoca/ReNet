using InternetCafe.Api.DTOs;
using InternetCafe.Api.Exceptions;
using InternetCafe.Api.Models;
using InternetCafe.Api.Repositories;

namespace InternetCafe.Api.Services;

public class ReportService
{
    private readonly ReportRepository _reportRepository;
    private readonly RentalRepository _rentalRepository;
    private readonly TimeProvider _timeProvider;

    public ReportService(
        ReportRepository reportRepository,
        RentalRepository rentalRepository,
        TimeProvider timeProvider)
    {
        _reportRepository = reportRepository;
        _rentalRepository = rentalRepository;
        _timeProvider = timeProvider;
    }

    public Task<ReportSummaryDto> GetSummaryAsync(DateOnly? from, DateOnly? to)
    {
        (DateTime startUtc, DateTime endUtc) = ResolveRange(from, to);
        return _reportRepository.GetSummaryAsync(startUtc, endUtc);
    }

    public Task<List<RevenuePointDto>> GetRevenueAsync(DateOnly? from, DateOnly? to, string groupBy)
    {
        (DateTime startUtc, DateTime endUtc) = ResolveRange(from, to);
        string unit = groupBy switch
        {
            "daily" => "day",
            "weekly" => "week",
            "monthly" => "month",
            _ => throw new InvalidInputException("groupBy değeri daily, weekly veya monthly olmalıdır.")
        };
        return _reportRepository.GetRevenueAsync(startUtc, endUtc, unit);
    }

    public async Task<List<ComputerUsageDto>> GetComputerUsageAsync(DateOnly? from, DateOnly? to)
    {
        (DateTime startUtc, DateTime endUtc) = ResolveRange(from, to);
        List<ComputerUsageDto> usages = await _reportRepository.GetComputerUsageAsync(startUtc, endUtc);

        long totalSeconds = usages.Sum(usage => usage.TotalSeconds);
        foreach (ComputerUsageDto usage in usages)
        {
            if (totalSeconds > 0)
            {
                usage.UsagePercent = Math.Round(100m * usage.TotalSeconds / totalSeconds, 1);
            }
        }

        return usages;
    }

    /// <summary>Bütün açık borçları müşteriye göre gruplar; en yüksek borç önce gelir.</summary>
    public async Task<List<CustomerDebtDto>> GetDebtsAsync()
    {
        List<Rental> debts = await _rentalRepository.GetDebtsAsync(null);
        DateTime now = _timeProvider.GetUtcNow().UtcDateTime;
        List<CustomerDebtDto> result = new List<CustomerDebtDto>();

        foreach (IGrouping<long, Rental> customerDebts in debts.GroupBy(debt => debt.CustomerId))
        {
            result.Add(new CustomerDebtDto
            {
                CustomerId = customerDebts.Key,
                CustomerName = customerDebts.Last().CustomerName,
                TotalDebt = customerDebts.Sum(debt => debt.TotalAmount ?? 0),
                Rentals = customerDebts.Select(debt => RentalMapper.ToDto(debt, now)).ToList()
            });
        }

        return result.OrderByDescending(debt => debt.TotalDebt).ToList();
    }

    /// <summary>Tarih verilmezse bugünü kullanır. Bitiş günü aralığa dahildir.</summary>
    private (DateTime StartUtc, DateTime EndUtc) ResolveRange(DateOnly? from, DateOnly? to)
    {
        DateOnly today = TurkeyTime.GetToday(_timeProvider.GetUtcNow().UtcDateTime);
        DateOnly firstDay = from ?? today;
        DateOnly lastDay = to ?? today;

        if (firstDay > lastDay)
        {
            throw new InvalidInputException("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
        }

        if (firstDay.Year < 2000 || lastDay.Year > 2200)
        {
            throw new InvalidInputException("Tarih aralığı geçersiz.");
        }

        return (TurkeyTime.GetStartOfDayUtc(firstDay), TurkeyTime.GetStartOfDayUtc(lastDay.AddDays(1)));
    }
}
