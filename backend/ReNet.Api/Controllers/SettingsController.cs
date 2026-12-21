using ReNet.Api.DTOs;
using ReNet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ReNet.Api.Controllers;

[ApiController]
[Route("api/settings")]
[Produces("application/json")]
public class SettingsController : ControllerBase
{
    private readonly SettingsService _settingsService;

    public SettingsController(SettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    /// <summary>Sistem ayarlarını getirir.</summary>
    [HttpGet("getSettings")]
    [ProducesResponseType<SettingsDto>(200)]
    public async Task<ActionResult<SettingsDto>> Get()
    {
        return Ok(await _settingsService.GetAsync());
    }

    /// <summary>Varsayılan saatlik ücreti değiştirir. Var olan bilgisayarları etkilemez.</summary>
    [HttpPut("putSettings")]
    [ProducesResponseType<SettingsDto>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    public async Task<ActionResult<SettingsDto>> Update(SettingsDto request)
    {
        return Ok(await _settingsService.UpdateAsync(request));
    }
}
