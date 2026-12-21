using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using InternetCafe.Api.Models;

namespace InternetCafe.Api.DTOs;

/// <summary>Oturum sonunda yöneticinin seçtiği işlem.</summary>
public enum SettlementOption
{
    Cash,
    Card,
    Debt
}

public class CollectPaymentRequest
{
    [Range(1, long.MaxValue, ErrorMessage = "Kiralama seçmelisiniz.")]
    public long RentalId { get; set; }

    [JsonRequired]
    public SettlementOption Option { get; set; }

    /// <summary>İsteğe bağlı kontrol. Gönderilirse toplam tutara eşit olmalıdır; kısmi ödeme alınmaz.</summary>
    public decimal? Amount { get; set; }
}

public class CollectDebtsRequest
{
    [Range(1, long.MaxValue, ErrorMessage = "Müşteri seçmelisiniz.")]
    public long CustomerId { get; set; }

    /// <summary>Kapatılacak borçlar. Boş bırakılırsa müşterinin bütün borçları kapatılır.</summary>
    public List<long>? RentalIds { get; set; }

    [JsonRequired]
    public PaymentMethod Method { get; set; }

    /// <summary>İsteğe bağlı kontrol. Gönderilirse borç toplamına eşit olmalıdır; kısmi ödeme alınmaz.</summary>
    public decimal? Amount { get; set; }
}

public class SettlementResultDto
{
    public RentalDto Rental { get; set; } = new();

    /// <summary>Borç yazıldıysa null.</summary>
    public PaymentDto? Payment { get; set; }
}

public class PaymentDto
{
    public long Id { get; set; }
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public PaymentMethod Method { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDebtPayment { get; set; }
    public DateTime PaidAt { get; set; }
    public List<PaymentAllocationDto> Allocations { get; set; } = new();
}

public class PaymentAllocationDto
{
    public long RentalId { get; set; }
    public string ComputerName { get; set; } = "";
    public string SalonName { get; set; } = "";
    public DateTime StartedAt { get; set; }
    public decimal Amount { get; set; }
}
