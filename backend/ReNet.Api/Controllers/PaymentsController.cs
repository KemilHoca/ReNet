using System.ComponentModel.DataAnnotations;
using ReNet.Api.DTOs;
using ReNet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ReNet.Api.Controllers;

[ApiController]
[Route("api/payments")]
[Produces("application/json")]
public class PaymentsController : ControllerBase
{
    private readonly PaymentService _paymentService;

    public PaymentsController(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    /// <summary>Tahsilat hareketlerini yeniden eskiye doğru sayfalar.</summary>
    [HttpGet("getPayments")]
    [ProducesResponseType<PagedResult<PaymentDto>>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    public async Task<ActionResult<PagedResult<PaymentDto>>> GetPage(
        [FromQuery, Range(1, 100000)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20)
    {
        return Ok(await _paymentService.GetPageAsync(page, pageSize));
    }

    /// <summary>Tek bir ödemeyi, kapattığı kiralamalarla birlikte getirir.</summary>
    [HttpGet("{id:long}/getPayment")]
    [ProducesResponseType<PaymentDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<PaymentDto>> GetById(long id)
    {
        return Ok(await _paymentService.GetByIdAsync(id));
    }

    /// <summary>Biten oturumu nakit, kart veya borç olarak kapatır; bilgisayar kapanır.</summary>
    [HttpPost("postCollect")]
    [ProducesResponseType<SettlementResultDto>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<SettlementResultDto>> Collect(CollectPaymentRequest request)
    {
        return Ok(await _paymentService.CollectAsync(request));
    }

    /// <summary>Müşterinin seçilen veya bütün borçlarını tek ödemeyle kapatır.</summary>
    [HttpPost("postCollectDebts")]
    [ProducesResponseType<PaymentDto>(201)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<PaymentDto>> CollectDebts(CollectDebtsRequest request)
    {
        PaymentDto payment = await _paymentService.CollectDebtsAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
    }
}
