using ReNet.Api.DTOs;
using ReNet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ReNet.Api.Controllers;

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
    [HttpGet("getSummary")]
    [ProducesResponseType<DashboardSummaryDto>(200)]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
    {
        return Ok(await _dashboardService.GetSummaryAsync());
    }

    /// <summary>Bitmemiş kiralamalar, geçen süre ve anlık ücretle birlikte.</summary>
    [HttpGet("getActiveRentals")]
    [ProducesResponseType<List<RentalDto>>(200)]
    public async Task<ActionResult<List<RentalDto>>> GetActiveRentals()
    {
        return Ok(await _rentalService.GetOpenAsync());
    }
}
