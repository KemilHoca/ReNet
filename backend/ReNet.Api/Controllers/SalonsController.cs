using ReNet.Api.DTOs;
using ReNet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ReNet.Api.Controllers;

[ApiController]
[Route("api/salons")]
[Produces("application/json")]
public class SalonsController : ControllerBase
{
    private readonly SalonService _salonService;

    public SalonsController(SalonService salonService)
    {
        _salonService = salonService;
    }

    /// <summary>Aktif salonları listeler.</summary>
    [HttpGet("getSalons")]
    [ProducesResponseType<List<SalonDto>>(200)]
    public async Task<ActionResult<List<SalonDto>>> GetAll()
    {
        return Ok(await _salonService.GetAllAsync());
    }

    /// <summary>Tek bir salonu getirir.</summary>
    [HttpGet("{id:long}/getSalon")]
    [ProducesResponseType<SalonDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<SalonDto>> GetById(long id)
    {
        return Ok(await _salonService.GetByIdAsync(id));
    }

    /// <summary>Bir portun hangi salona ait olduğunu bulur. Simülasyon ekranı kullanır.</summary>
    [HttpGet("getResolvePort/{port:int}")]
    [ProducesResponseType<SalonDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<SalonDto>> ResolvePort(int port)
    {
        return Ok(await _salonService.GetByPortAsync(port));
    }

    /// <summary>Salon oluşturur ve portunu gerçekten dinlemeye başlar.</summary>
    [HttpPost("postSalon")]
    [ProducesResponseType<SalonDto>(201)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<SalonDto>> Create(SaveSalonRequest request)
    {
        SalonDto salon = await _salonService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = salon.Id }, salon);
    }

    /// <summary>Salonu günceller. Port değişirse eski port kapanır, yenisi açılır.</summary>
    [HttpPut("{id:long}/putSalon")]
    [ProducesResponseType<SalonDto>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<SalonDto>> Update(long id, SaveSalonRequest request)
    {
        return Ok(await _salonService.UpdateAsync(id, request));
    }

    /// <summary>Boş salonu arşivler ve portunu kapatır.</summary>
    [HttpDelete("{id:long}/deleteSalon")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<IActionResult> Delete(long id)
    {
        await _salonService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>Kapalı kalmış salon portunu yeniden açmayı dener.</summary>
    [HttpPost("{id:long}/postStartHost")]
    [ProducesResponseType<SalonDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<SalonDto>> StartHost(long id)
    {
        return Ok(await _salonService.StartHostAsync(id));
    }
}
