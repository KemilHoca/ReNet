using InternetCafe.Api.DTOs;
using InternetCafe.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InternetCafe.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Produces("application/json")]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _dashboardService;
    private readonly RentalService _rentalService;

    public DashboardController(DashboardService dashboardService, RentalService rentalService)
    {
        _dashboardService = dashboardService;
        _rentalService = rentalService;
    }

    /// <summary>Bilgisayar sayıları, salon dağılımı ve günlük finans özeti.</summary>
    [HttpGet("summary")]
    [ProducesResponseType<DashboardSummaryDto>(200)]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
    {
        return Ok(await _dashboardService.GetSummaryAsync());
    }

    /// <summary>Bitmemiş kiralamalar, geçen süre ve anlık ücretle birlikte.</summary>
    [HttpGet("active-rentals")]
    [ProducesResponseType<List<RentalDto>>(200)]
    public async Task<ActionResult<List<RentalDto>>> GetActiveRentals()
    {
        return Ok(await _rentalService.GetOpenAsync());
    }
}
