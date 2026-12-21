using System.ComponentModel.DataAnnotations;
using InternetCafe.Api.Models;

namespace InternetCafe.Api.DTOs;

public class RentalDto
{
    public long Id { get; set; }
    public long ComputerId { get; set; }
    public string ComputerName { get; set; } = "";
    public bool ComputerArchived { get; set; }
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public bool CustomerArchived { get; set; }
    public long SalonId { get; set; }
    public string SalonName { get; set; } = "";
    public int SalonPort { get; set; }
    public bool SalonArchived { get; set; }

    /// <summary>Kiralama başladığı andaki saatlik ücret.</summary>
    public decimal HourlyRate { get; set; }

    public RentalStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }

    /// <summary>Duraklatmalar çıkarılmış süre. Arayüzdeki sayaç bu değerin üzerine sayar.</summary>
    public long ElapsedMilliseconds { get; set; }

    public long BillableSeconds { get; set; }

    /// <summary>Süren oturumda tamamlanan dakikaların ücreti; dakikada bir değişir.</summary>
    public decimal LiveAmount { get; set; }

    /// <summary>Oturum bitince saniyesine kadar hesaplanan kesin tutar.</summary>
    public decimal? TotalAmount { get; set; }

    public bool IsLocked { get; set; }
    public DateTime? LastRestartedAt { get; set; }
    public List<RentalPauseDto> Pauses { get; set; } = new();
}

public class RentalPauseDto
{
    public DateTime PausedAt { get; set; }
    public DateTime? ResumedAt { get; set; }
}

public class StartRentalRequest
{
    [Range(1, long.MaxValue, ErrorMessage = "Bilgisayar seçmelisiniz.")]
    public long ComputerId { get; set; }

    [Range(1, long.MaxValue, ErrorMessage = "Müşteri seçmelisiniz.")]
    public long CustomerId { get; set; }

    /// <summary>Müşterinin açık borcu varken yönetici devam etmeyi onayladı mı?</summary>
    public bool AcceptDebtWarning { get; set; }
}
