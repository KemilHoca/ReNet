using InternetCafe.Api.DTOs;
using InternetCafe.Api.Exceptions;
using InternetCafe.Api.Models;
using InternetCafe.Api.Repositories;

namespace InternetCafe.Api.Services;

public class RentalService
{
    private const int MaxFinishAttempts = 3;

    private readonly RentalRepository _rentalRepository;
    private readonly ComputerRepository _computerRepository;
    private readonly CustomerRepository _customerRepository;
    private readonly TimeProvider _timeProvider;

    public RentalService(
        RentalRepository rentalRepository,
        ComputerRepository computerRepository,
        CustomerRepository customerRepository,
        TimeProvider timeProvider)
    {
        _rentalRepository = rentalRepository;
        _computerRepository = computerRepository;
        _customerRepository = customerRepository;
        _timeProvider = timeProvider;
    }

    private DateTime UtcNow => _timeProvider.GetUtcNow().UtcDateTime;

    public async Task<PagedResult<RentalDto>> GetPageAsync(
        RentalStatus? status, long? computerId, int page, int pageSize)
    {
        int offset = (page - 1) * pageSize;
        List<Rental> rentals = await _rentalRepository.GetPageAsync(status, computerId, pageSize, offset);
        long totalCount = await _rentalRepository.CountAsync(status, computerId);

        return new PagedResult<RentalDto>
        {
            Items = ToDtos(rentals),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    /// <summary>Süren, duraklatılmış ve tahsilat bekleyen kiralamalar.</summary>
    public async Task<List<RentalDto>> GetOpenAsync()
    {
        List<Rental> rentals = await _rentalRepository.GetOpenAsync();
        return ToDtos(rentals);
    }

    public async Task<RentalDto> GetByIdAsync(long id)
    {
        Rental rental = await FindRentalAsync(id);
        return RentalMapper.ToDto(rental, UtcNow);
    }

    public async Task<RentalDto> StartAsync(StartRentalRequest request)
    {
        Computer? computer = await _computerRepository.GetByIdAsync(request.ComputerId);
        if (computer == null)
        {
            throw new NotFoundException("Bilgisayar bulunamadı.");
        }

        Customer? customer = await _customerRepository.GetByIdAsync(request.CustomerId);
        if (customer == null)
        {
            throw new NotFoundException("Müşteri bulunamadı.");
        }

        if (customer.TotalDebt > 0 && !request.AcceptDebtWarning)
        {
            throw new ConflictException("Müşterinin ödenmemiş borcu var. Devam etmek için borç uyarısını onaylayın.");
        }

        long? rentalId = await _rentalRepository.StartAsync(computer.Id, customer.Id, UtcNow);
        if (rentalId == null)
        {
            // Kontrol ile kayıt arasında bilgisayar veya müşteri silinmiş.
            throw new ConflictException("Bilgisayar veya müşteri artık kullanılamıyor.");
        }

        return await GetByIdAsync(rentalId.Value);
    }

    public async Task<RentalDto> PauseAsync(long id)
    {
        await FindRentalAsync(id);
        bool paused = await _rentalRepository.PauseAsync(id, UtcNow);
        return await ReturnOrThrowAsync(id, paused, "Yalnızca süren bir kiralama duraklatılabilir.");
    }

    public async Task<RentalDto> ResumeAsync(long id)
    {
        await FindRentalAsync(id);
        bool resumed = await _rentalRepository.ResumeAsync(id, UtcNow);
        return await ReturnOrThrowAsync(id, resumed, "Yalnızca duraklatılmış bir kiralama devam ettirilebilir.");
    }

    public async Task<RentalDto> SetLockedAsync(long id, bool isLocked)
    {
        await FindRentalAsync(id);
        bool updated = await _rentalRepository.SetLockedAsync(id, isLocked);
        return await ReturnOrThrowAsync(id, updated, "Açık olmayan bilgisayarın kilidi değiştirilemez.");
    }

    public async Task<RentalDto> RestartAsync(long id)
    {
        await FindRentalAsync(id);
        bool restarted = await _rentalRepository.RestartAsync(id, UtcNow);
        return await ReturnOrThrowAsync(id, restarted, "Açık olmayan bilgisayar yeniden başlatılamaz.");
    }

    /// <summary>
    /// Süreyi durdurur ve kesin tutarı hesaplar. Bilgisayar, ödeme veya borç kaydına kadar açık kalır.
    /// İkinci ekrandan tekrar çağrılırsa yeni hesap yapmaz, aynı sonucu döndürür.
    /// </summary>
    public async Task<RentalDto> CompleteAsync(long id)
    {
        Rental rental = await FindRentalAsync(id);
        if (rental.Status == RentalStatus.AwaitingPayment)
        {
            return RentalMapper.ToDto(rental, UtcNow);
        }

        return await FinishAsync(id, RentalStatus.AwaitingPayment);
    }

    /// <summary>Yanlışlıkla başlatılan kiralamayı ücretsiz kapatır.</summary>
    public Task<RentalDto> CancelAsync(long id)
    {
        return FinishAsync(id, RentalStatus.Cancelled);
    }

    private async Task<RentalDto> FinishAsync(long id, RentalStatus newStatus)
    {
        // Hesap sırasında başka ekrandan duraklatma/devam gelirse kayıt yazılmaz; güncel veriyle yeniden denenir.
        for (int attempt = 0; attempt < MaxFinishAttempts; attempt++)
        {
            Rental rental = await FindRentalAsync(id);
            if (rental.Status != RentalStatus.Active && rental.Status != RentalStatus.Paused)
            {
                throw new ConflictException("Bu kiralama zaten sonlandırılmış.");
            }

            DateTime endedAt = UtcNow;
            long seconds = RentalCalculator.CalculateBillableSeconds(rental.StartedAt, endedAt, rental.Pauses);
            decimal amount = 0;
            if (newStatus != RentalStatus.Cancelled)
            {
                amount = RentalCalculator.CalculateAmount(rental.HourlyRate, seconds);
            }

            bool finished = await _rentalRepository.FinishAsync(rental, newStatus, endedAt, seconds, amount);
            if (finished)
            {
                return await GetByIdAsync(id);
            }
        }

        throw new ConflictException("Kiralama aynı anda başka bir ekrandan değiştirildi. Tekrar deneyin.");
    }

    private async Task<Rental> FindRentalAsync(long id)
    {
        Rental? rental = await _rentalRepository.GetByIdAsync(id);
        return rental ?? throw new NotFoundException("Kiralama bulunamadı.");
    }

    private async Task<RentalDto> ReturnOrThrowAsync(long id, bool succeeded, string errorMessage)
    {
        if (!succeeded)
        {
            throw new ConflictException(errorMessage);
        }

        return await GetByIdAsync(id);
    }

    private List<RentalDto> ToDtos(List<Rental> rentals)
    {
        DateTime now = UtcNow;
        return rentals.Select(rental => RentalMapper.ToDto(rental, now)).ToList();
    }
}
