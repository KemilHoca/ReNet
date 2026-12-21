using ReNet.Api.DTOs;
using ReNet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ReNet.Api.Controllers;

[ApiController]
[Route("api/computers")]
[Produces("application/json")]
public class ComputersController : ControllerBase
{
    private readonly ComputerService _computerService;

    public ComputersController(ComputerService computerService)
    {
        _computerService = computerService;
    }

    /// <summary>Bilgisayarları durum ve açık kiralama bilgisiyle listeler.</summary>
    [HttpGet("getComputers")]
    [ProducesResponseType<List<ComputerDto>>(200)]
    public async Task<ActionResult<List<ComputerDto>>> GetAll([FromQuery] long? salonId)
    {
        return Ok(await _computerService.GetAllAsync(salonId));
    }

    /// <summary>Tek bir bilgisayarı getirir.</summary>
    [HttpGet("{id:long}/getComputer")]
    [ProducesResponseType<ComputerDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<ComputerDto>> GetById(long id)
    {
        return Ok(await _computerService.GetByIdAsync(id));
    }

    /// <summary>Bilgisayar ekler. En az bir salon bulunmalıdır.</summary>
    [HttpPost("postComputer")]
    [ProducesResponseType<ComputerDto>(201)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<ComputerDto>> Create(CreateComputerRequest request)
    {
        ComputerDto computer = await _computerService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = computer.Id }, computer);
    }

    /// <summary>Donanım bilgilerini ve saatlik ücreti günceller.</summary>
    [HttpPut("{id:long}/putComputer")]
    [ProducesResponseType<ComputerDto>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<ComputerDto>> Update(long id, UpdateComputerRequest request)
    {
        return Ok(await _computerService.UpdateAsync(id, request));
    }

    /// <summary>Bilgisayarı arşivler; geçmiş kiralamaları korunur.</summary>
    [HttpDelete("{id:long}/deleteComputer")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<IActionResult> Delete(long id)
    {
        await _computerService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>Bilgisayarı başka salona taşır. Aktif kiralama varsa taşınamaz.</summary>
    [HttpPut("{id:long}/putMove")]
    [ProducesResponseType<ComputerDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<ComputerDto>> Move(long id, MoveComputerRequest request)
    {
        return Ok(await _computerService.MoveAsync(id, request.SalonId));
    }

    /// <summary>Bir salondaki bilgisayarların sırasını kaydeder.</summary>
    [HttpPut("putReorder")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<IActionResult> Reorder(ReorderComputersRequest request)
    {
        await _computerService.ReorderAsync(request);
        return NoContent();
    }

    /// <summary>Seçilen bilgisayarların saatlik ücretini tek işlemde günceller.</summary>
    [HttpPut("putBulkPrice")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<IActionResult> UpdatePrices(BulkPriceRequest request)
    {
        await _computerService.UpdatePricesAsync(request);
        return NoContent();
    }

    /// <summary>Bilgisayarın salon portundaki simülasyon adresini döndürür.</summary>
    [HttpGet("{id:long}/getSimulationUrl")]
    [ProducesResponseType<SimulationUrlDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<SimulationUrlDto>> GetSimulationUrl(long id)
    {
        return Ok(await _computerService.GetSimulationUrlAsync(id));
    }
}
