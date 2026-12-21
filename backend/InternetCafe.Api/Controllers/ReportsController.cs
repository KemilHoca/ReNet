using InternetCafe.Api.DTOs;
using InternetCafe.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InternetCafe.Api.Controllers;

/// <summary>from ve to Türkiye takvim günleridir (yyyy-MM-dd) ve ikisi de aralığa dahildir.</summary>
[ApiController]
[Route("api/reports")]
[Produces("application/json")]
public class ReportsController : ControllerBase
{
    private readonly ReportService _reportService;

    public ReportsController(ReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>Toplam hesap, tahsilat, borç ve kiralama sayısı.</summary>
    [HttpGet("summary")]
    [ProducesResponseType<ReportSummaryDto>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    public async Task<ActionResult<ReportSummaryDto>> GetSummary([FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        return Ok(await _reportService.GetSummaryAsync(from, to));
    }

    /// <summary>Dönemlere göre hesap ve tahsilat. groupBy: daily, weekly, monthly.</summary>
    [HttpGet("revenue")]
    [ProducesResponseType<List<RevenuePointDto>>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    public async Task<ActionResult<List<RevenuePointDto>>> GetRevenue(
        [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] string groupBy = "daily")
    {
        return Ok(await _reportService.GetRevenueAsync(from, to, groupBy));
    }

    /// <summary>Bilgisayar bazında süre, kiralama sayısı ve toplam hesap.</summary>
    [HttpGet("computer-usage")]
    [ProducesResponseType<List<ComputerUsageDto>>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    public async Task<ActionResult<List<ComputerUsageDto>>> GetComputerUsage(
        [FromQuery] DateOnly? from, [FromQuery] DateOnly? to)
    {
        return Ok(await _reportService.GetComputerUsageAsync(from, to));
    }

    /// <summary>Müşteri bazında bütün açık borçlar.</summary>
    [HttpGet("debts")]
    [ProducesResponseType<List<CustomerDebtDto>>(200)]
    public async Task<ActionResult<List<CustomerDebtDto>>> GetDebts()
    {
        return Ok(await _reportService.GetDebtsAsync());
    }
}
