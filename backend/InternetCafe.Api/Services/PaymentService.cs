using InternetCafe.Api.DTOs;
using InternetCafe.Api.Exceptions;
using InternetCafe.Api.Models;
using InternetCafe.Api.Repositories;

namespace InternetCafe.Api.Services;

public class PaymentService
{
    private const string PartialPaymentMessage = "Kısmi ödeme alınamaz. Tutarın tamamı tahsil edilmelidir.";

    private readonly PaymentRepository _paymentRepository;
    private readonly RentalRepository _rentalRepository;
    private readonly RentalService _rentalService;
    private readonly TimeProvider _timeProvider;

    public PaymentService(
        PaymentRepository paymentRepository,
        RentalRepository rentalRepository,
        RentalService rentalService,
        TimeProvider timeProvider)
    {
        _paymentRepository = paymentRepository;
        _rentalRepository = rentalRepository;
        _rentalService = rentalService;
        _timeProvider = timeProvider;
    }

    private DateTime UtcNow => _timeProvider.GetUtcNow().UtcDateTime;

    public async Task<PagedResult<PaymentDto>> GetPageAsync(int page, int pageSize)
    {
        int offset = (page - 1) * pageSize;
        List<Payment> payments = await _paymentRepository.GetPageAsync(pageSize, offset);
        long totalCount = await _paymentRepository.CountAsync();

        return new PagedResult<PaymentDto>
        {
            Items = payments.Select(ToDto).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PaymentDto> GetByIdAsync(long id)
    {
        Payment? payment = await _paymentRepository.GetByIdAsync(id);
        if (payment == null)
        {
            throw new NotFoundException("Ödeme bulunamadı.");
        }

        return ToDto(payment);
    }

    /// <summary>
    /// Sonlandırılmış oturumu nakit, kart veya borç olarak kapatır.
    /// Bu işlemden sonra bilgisayar kapanır.
    /// </summary>
    public async Task<SettlementResultDto> CollectAsync(CollectPaymentRequest request)
    {
        RentalDto rental = await _rentalService.GetByIdAsync(request.RentalId);
        if (rental.Status == RentalStatus.Active || rental.Status == RentalStatus.Paused)
        {
            throw new ConflictException("Tahsilat için önce kiralamayı sonlandırın.");
        }

        if (request.Amount != null && request.Amount != rental.TotalAmount)
        {
            throw new InvalidInputException(PartialPaymentMessage);
        }

        PaymentDto? payment = null;
        if (request.Option == SettlementOption.Debt)
        {
            await SaveAsDebtAsync(rental);
        }
        else
        {
            PaymentMethod method = request.Option == SettlementOption.Cash ? PaymentMethod.Cash : PaymentMethod.Card;
            long? paymentId = await _paymentRepository.CollectRentalAsync(rental.Id, method, UtcNow);
            if (paymentId == null)
            {
                throw AlreadySettled();
            }

            payment = await GetByIdAsync(paymentId.Value);
        }

        return new SettlementResultDto
        {
            Rental = await _rentalService.GetByIdAsync(rental.Id),
            Payment = payment
        };
    }

    /// <summary>Müşterinin seçilen borçlarını (seçim yoksa hepsini) tek ödemeyle tamamen kapatır.</summary>
    public async Task<PaymentDto> CollectDebtsAsync(CollectDebtsRequest request)
    {
        List<Rental> debts = await FindDebtsToCollectAsync(request.CustomerId, request.RentalIds);

        decimal totalDebt = debts.Sum(debt => debt.TotalAmount ?? 0);
        if (request.Amount != null && request.Amount != totalDebt)
        {
            throw new InvalidInputException(PartialPaymentMessage);
        }

        long[] rentalIds = debts.Select(debt => debt.Id).ToArray();
        long? paymentId = await _paymentRepository.CollectDebtsAsync(
            request.CustomerId, rentalIds, request.Method, UtcNow);
        if (paymentId == null)
        {
            throw new ConflictException("Borçlar bu sırada başka bir ekrandan kapatılmış. Listeyi yenileyin.");
        }

        return await GetByIdAsync(paymentId.Value);
    }

    private async Task<List<Rental>> FindDebtsToCollectAsync(long customerId, List<long>? selectedRentalIds)
    {
        List<Rental> debts = await _rentalRepository.GetDebtsAsync(customerId);

        if (selectedRentalIds != null && selectedRentalIds.Count > 0)
        {
            List<long> uniqueIds = selectedRentalIds.Distinct().ToList();
            debts = debts.Where(debt => uniqueIds.Contains(debt.Id)).ToList();
            if (debts.Count != uniqueIds.Count)
            {
                throw new ConflictException("Seçilen borçlardan biri bu müşteriye ait değil veya zaten ödenmiş.");
            }
        }

        if (debts.Count == 0)
        {
            throw new ConflictException("Müşterinin ödenmemiş borcu yok.");
        }

        return debts;
    }

    private async Task SaveAsDebtAsync(RentalDto rental)
    {
        if (rental.Status == RentalStatus.AwaitingPayment && rental.TotalAmount == 0)
        {
            throw new ConflictException("Tutar sıfır olduğu için borç kaydı oluşturulamaz.");
        }

        bool saved = await _paymentRepository.MarkAsDebtAsync(rental.Id);
        if (!saved)
        {
            throw AlreadySettled();
        }
    }

    private static ConflictException AlreadySettled()
    {
        return new ConflictException("Bu kiralamanın tahsilat işlemi zaten tamamlanmış.");
    }

    private static PaymentDto ToDto(Payment payment)
    {
        return new PaymentDto
        {
            Id = payment.Id,
            CustomerId = payment.CustomerId,
            CustomerName = payment.CustomerName,
            Method = payment.Method,
            TotalAmount = payment.TotalAmount,
            IsDebtPayment = payment.IsDebtPayment,
            PaidAt = payment.PaidAt,
            Allocations = payment.Allocations.Select(ToAllocationDto).ToList()
        };
    }

    private static PaymentAllocationDto ToAllocationDto(PaymentAllocation allocation)
    {
        return new PaymentAllocationDto
        {
            RentalId = allocation.RentalId,
            ComputerName = allocation.ComputerName,
            SalonName = allocation.SalonName,
            StartedAt = allocation.StartedAt,
            Amount = allocation.Amount
        };
    }
}
