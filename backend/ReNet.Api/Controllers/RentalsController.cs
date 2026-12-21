using System.ComponentModel.DataAnnotations;
using ReNet.Api.DTOs;
using ReNet.Api.Models;
using ReNet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ReNet.Api.Controllers;

[ApiController]
[Route("api/rentals")]
[Produces("application/json")]
public class RentalsController : ControllerBase
{
    private readonly RentalService _rentalService;

    public RentalsController(RentalService rentalService)
    {
        _rentalService = rentalService;
    }

    /// <summary>Kiralama geçmişini yeniden eskiye doğru sayfalar.</summary>
    [HttpGet("getRentals")]
    [ProducesResponseType<PagedResult<RentalDto>>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    public async Task<ActionResult<PagedResult<RentalDto>>> GetPage(
        [FromQuery] RentalStatus? status,
        [FromQuery] long? computerId,
        [FromQuery, Range(1, 100000)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20)
    {
        return Ok(await _rentalService.GetPageAsync(status, computerId, page, pageSize));
    }

    /// <summary>Süren, duraklatılmış ve tahsilat bekleyen kiralamalar.</summary>
    [HttpGet("getActive")]
    [ProducesResponseType<List<RentalDto>>(200)]
    public async Task<ActionResult<List<RentalDto>>> GetActive()
    {
        return Ok(await _rentalService.GetOpenAsync());
    }

    /// <summary>Tek bir kiralamayı getirir.</summary>
    [HttpGet("{id:long}/getRental")]
    [ProducesResponseType<RentalDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<RentalDto>> GetById(long id)
    {
        return Ok(await _rentalService.GetByIdAsync(id));
    }

    /// <summary>Kiralamanın o andaki süresi ve ücreti.</summary>
    [HttpGet("{id:long}/getLive")]
    [ProducesResponseType<RentalDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<RentalDto>> GetLive(long id)
    {
        return Ok(await _rentalService.GetByIdAsync(id));
    }

    /// <summary>Müşteriyi bilgisayara atar ve süreyi başlatır.</summary>
    [HttpPost("postStart")]
    [ProducesResponseType<RentalDto>(201)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<RentalDto>> Start(StartRentalRequest request)
    {
        RentalDto rental = await _rentalService.StartAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = rental.Id }, rental);
    }

    /// <summary>Kiralamayı ücretsiz iptal eder.</summary>
    [HttpPost("{id:long}/postCancel")]
    [ProducesResponseType<RentalDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<RentalDto>> Cancel(long id)
    {
        return Ok(await _rentalService.CancelAsync(id));
    }

    /// <summary>Süreyi ve ücreti durdurur.</summary>
    [HttpPost("{id:long}/postPause")]
    [ProducesResponseType<RentalDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<RentalDto>> Pause(long id)
    {
        return Ok(await _rentalService.PauseAsync(id));
    }

    /// <summary>Duraklatılan süreyi kaldığı yerden sürdürür.</summary>
    [HttpPost("{id:long}/postResume")]
    [ProducesResponseType<RentalDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<RentalDto>> Resume(long id)
    {
        return Ok(await _rentalService.ResumeAsync(id));
    }

    /// <summary>Süreyi bitirir ve kesin tutarı hesaplar. Ardından tahsilat yapılmalıdır.</summary>
    [HttpPost("{id:long}/postComplete")]
    [ProducesResponseType<RentalDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<RentalDto>> Complete(long id)
    {
        return Ok(await _rentalService.CompleteAsync(id));
    }

    /// <summary>Kilit ekranını açar. Süre ve ücret işlemeye devam eder.</summary>
    [HttpPost("{id:long}/postLock")]
    [ProducesResponseType<RentalDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<RentalDto>> Lock(long id)
    {
        return Ok(await _rentalService.SetLockedAsync(id, true));
    }

    /// <summary>Kilit ekranını kapatır.</summary>
    [HttpPost("{id:long}/postUnlock")]
    [ProducesResponseType<RentalDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<RentalDto>> Unlock(long id)
    {
        return Ok(await _rentalService.SetLockedAsync(id, false));
    }

    /// <summary>Bilgisayarı yeniden başlatır (masaüstüne döner). Süreyi etkilemez.</summary>
    [HttpPost("{id:long}/postRestart")]
    [ProducesResponseType<RentalDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<RentalDto>> Restart(long id)
    {
        return Ok(await _rentalService.RestartAsync(id));
    }

    /// <summary>Simülasyondaki "Kapat" düğmesi. complete ile aynı işi yapar.</summary>
    [HttpPost("{id:long}/postShutdown")]
    [ProducesResponseType<RentalDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<RentalDto>> Shutdown(long id)
    {
        return Ok(await _rentalService.CompleteAsync(id));
    }
}
