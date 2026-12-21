using InternetCafe.Api.DTOs;
using InternetCafe.Api.Exceptions;
using InternetCafe.Api.Models;
using InternetCafe.Api.Repositories;

namespace InternetCafe.Api.Services;

public class CustomerService
{
    private readonly CustomerRepository _customerRepository;
    private readonly RentalRepository _rentalRepository;
    private readonly TimeProvider _timeProvider;

    public CustomerService(
        CustomerRepository customerRepository,
        RentalRepository rentalRepository,
        TimeProvider timeProvider)
    {
        _customerRepository = customerRepository;
        _rentalRepository = rentalRepository;
        _timeProvider = timeProvider;
    }

    public async Task<List<CustomerDto>> SearchAsync(string? search)
    {
        List<Customer> customers = await _customerRepository.SearchAsync(search?.Trim() ?? "");
        return customers.Select(ToDto).ToList();
    }

    public async Task<CustomerDto> GetByIdAsync(long id)
    {
        Customer customer = await FindCustomerAsync(id);
        return ToDto(customer);
    }

    public async Task<List<CustomerDto>> FindDuplicatesAsync(string firstName, string lastName, string? phone)
    {
        List<Customer> customers = await _customerRepository.FindDuplicatesAsync(firstName, lastName, phone);
        return customers.Select(ToDto).ToList();
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerRequest request)
    {
        if (!request.AllowDuplicate)
        {
            List<Customer> duplicates = await _customerRepository.FindDuplicatesAsync(
                request.FirstName, request.LastName, request.Phone);
            if (duplicates.Count > 0)
            {
                throw new ConflictException("Aynı ad, soyad ve telefonla kayıtlı bir müşteri var.");
            }
        }

        long id = await _customerRepository.CreateAsync(
            request.FirstName.Trim(), request.LastName.Trim(), CleanPhone(request.Phone));
        return await GetByIdAsync(id);
    }

    public async Task<CustomerDto> UpdateAsync(long id, UpdateCustomerRequest request)
    {
        bool updated = await _customerRepository.UpdateAsync(
            id, request.FirstName.Trim(), request.LastName.Trim(), CleanPhone(request.Phone));
        if (!updated)
        {
            throw CustomerNotFound();
        }

        return await GetByIdAsync(id);
    }

    /// <summary>Geçmişi olmayan müşteri tamamen silinir, geçmişi olan arşivlenir.</summary>
    public async Task DeleteAsync(long id)
    {
        Customer customer = await FindCustomerAsync(id);
        if (customer.HasOpenRental)
        {
            throw new ConflictException("Aktif kiralaması bulunan müşteri silinemez.");
        }

        if (customer.TotalDebt > 0)
        {
            throw new ConflictException("Borcu bulunan müşteri silinemez.");
        }

        bool deleted = await _customerRepository.DeleteOrArchiveAsync(id);
        if (!deleted)
        {
            throw new ConflictException("Müşterinin aktif kiralaması veya borcu olduğu için silinemedi.");
        }
    }

    public async Task<List<RentalDto>> GetRentalsAsync(long id)
    {
        await FindCustomerAsync(id);
        List<Rental> rentals = await _rentalRepository.GetByCustomerAsync(id);
        return ToRentalDtos(rentals);
    }

    public async Task<List<RentalDto>> GetDebtsAsync(long id)
    {
        await FindCustomerAsync(id);
        List<Rental> debts = await _rentalRepository.GetDebtsAsync(id);
        return ToRentalDtos(debts);
    }

    private async Task<Customer> FindCustomerAsync(long id)
    {
        Customer? customer = await _customerRepository.GetByIdAsync(id);
        return customer ?? throw CustomerNotFound();
    }

    private static NotFoundException CustomerNotFound()
    {
        return new NotFoundException("Müşteri bulunamadı.");
    }

    private static string? CleanPhone(string? phone)
    {
        return string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
    }

    private List<RentalDto> ToRentalDtos(List<Rental> rentals)
    {
        DateTime now = _timeProvider.GetUtcNow().UtcDateTime;
        return rentals.Select(rental => RentalMapper.ToDto(rental, now)).ToList();
    }

    private static CustomerDto ToDto(Customer customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Phone = customer.Phone,
            CreatedAt = customer.CreatedAt,
            TotalDebt = customer.TotalDebt,
            RentalCount = customer.RentalCount,
            HasOpenRental = customer.HasOpenRental
        };
    }
}
