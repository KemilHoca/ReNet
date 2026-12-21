using InternetCafe.Api.DTOs;
using InternetCafe.Api.Models;
using InternetCafe.Api.Repositories;

namespace InternetCafe.Api.Services;

public class DashboardService
{
    private readonly SalonService _salonService;
    private readonly ComputerService _computerService;
    private readonly ReportService _reportService;
    private readonly ReportRepository _reportRepository;

    public DashboardService(
        SalonService salonService,
        ComputerService computerService,
        ReportService reportService,
        ReportRepository reportRepository)
    {
        _salonService = salonService;
        _computerService = computerService;
        _reportService = reportService;
        _reportRepository = reportRepository;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        List<SalonDto> salons = await _salonService.GetAllAsync();
        List<ComputerDto> computers = await _computerService.GetAllAsync(null);
        ReportSummaryDto today = await _reportService.GetSummaryAsync(null, null);
        decimal outstandingDebt = await _reportRepository.GetTotalOutstandingDebtAsync();

        return new DashboardSummaryDto
        {
            TotalComputers = computers.Count,
            InUseComputers = CountByStatus(computers, ComputerStatus.InUse),
            OffComputers = CountByStatus(computers, ComputerStatus.Off),
            PausedComputers = CountByStatus(computers, ComputerStatus.Paused),
            TodayBilled = today.TotalBilled,
            TodayCollected = today.TotalCollected,
            TodayCash = today.CashCollected,
            TodayCard = today.CardCollected,
            OutstandingDebt = outstandingDebt,
            Salons = salons.Select(salon => CreateDistribution(salon, computers)).ToList()
        };
    }

    private static SalonDistributionDto CreateDistribution(SalonDto salon, List<ComputerDto> allComputers)
    {
        List<ComputerDto> computers = allComputers.Where(computer => computer.SalonId == salon.Id).ToList();
        return new SalonDistributionDto
        {
            SalonId = salon.Id,
            SalonName = salon.Name,
            TotalComputers = computers.Count,
            InUseComputers = CountByStatus(computers, ComputerStatus.InUse),
            PausedComputers = CountByStatus(computers, ComputerStatus.Paused),
            OffComputers = CountByStatus(computers, ComputerStatus.Off)
        };
    }

    private static int CountByStatus(List<ComputerDto> computers, ComputerStatus status)
    {
        return computers.Count(computer => computer.Status == status);
    }
}
