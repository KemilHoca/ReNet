using System.ComponentModel.DataAnnotations;
using ReNet.Api.DTOs;
using ReNet.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ReNet.Api.Controllers;

[ApiController]
[Route("api/customers")]
[Produces("application/json")]
public class CustomersController : ControllerBase
{
    private readonly CustomerService _customerService;

    public CustomersController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    /// <summary>Müşterileri listeler; search isim ve telefonda arar.</summary>
    [HttpGet("getCustomers")]
    [ProducesResponseType<List<CustomerDto>>(200)]
    public async Task<ActionResult<List<CustomerDto>>> Search([FromQuery] string? search)
    {
        return Ok(await _customerService.SearchAsync(search));
    }

    /// <summary>Tek bir müşteriyi getirir.</summary>
    [HttpGet("{id:long}/getCustomer")]
    [ProducesResponseType<CustomerDto>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<CustomerDto>> GetById(long id)
    {
        return Ok(await _customerService.GetByIdAsync(id));
    }

    /// <summary>Aynı ad, soyad ve telefona sahip kayıtları döndürür; yoksa boş liste.</summary>
    [HttpGet("getCheckDuplicate")]
    [ProducesResponseType<List<CustomerDto>>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    public async Task<ActionResult<List<CustomerDto>>> CheckDuplicate(
        [FromQuery, Required] string firstName, [FromQuery, Required] string lastName, [FromQuery] string? phone)
    {
        return Ok(await _customerService.FindDuplicatesAsync(firstName, lastName, phone));
    }

    /// <summary>Müşteri ekler. Mükerrer kayıtta allowDuplicate gönderilmezse 409 döner.</summary>
    [HttpPost("postCustomer")]
    [ProducesResponseType<CustomerDto>(201)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<ActionResult<CustomerDto>> Create(CreateCustomerRequest request)
    {
        CustomerDto customer = await _customerService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customer);
    }

    /// <summary>Müşteri bilgilerini günceller. Eski kiralamalardaki isim değişmez.</summary>
    [HttpPut("{id:long}/putCustomer")]
    [ProducesResponseType<CustomerDto>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<CustomerDto>> Update(long id, UpdateCustomerRequest request)
    {
        return Ok(await _customerService.UpdateAsync(id, request));
    }

    /// <summary>Geçmişi yoksa siler, varsa arşivler. Borçlu müşteri silinemez.</summary>
    [HttpDelete("{id:long}/deleteCustomer")]
    [ProducesResponseType(204)]
    [ProducesResponseType<ErrorResponse>(404)]
    [ProducesResponseType<ErrorResponse>(409)]
    public async Task<IActionResult> Delete(long id)
    {
        await _customerService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>Müşterinin bütün kiralama geçmişi.</summary>
    [HttpGet("{id:long}/getRentals")]
    [ProducesResponseType<List<RentalDto>>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<List<RentalDto>>> GetRentals(long id)
    {
        return Ok(await _customerService.GetRentalsAsync(id));
    }

    /// <summary>Müşterinin ödenmemiş borçları.</summary>
    [HttpGet("{id:long}/getDebts")]
    [ProducesResponseType<List<RentalDto>>(200)]
    [ProducesResponseType<ErrorResponse>(404)]
    public async Task<ActionResult<List<RentalDto>>> GetDebts(long id)
    {
        return Ok(await _customerService.GetDebtsAsync(id));
    }
}
