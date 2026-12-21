namespace InternetCafe.Api.Models;

public class Rental
{
    public long Id { get; set; }
    public long ComputerId { get; set; }
    public long CustomerId { get; set; }
    public long SalonId { get; set; }

    // Kiralama anındaki bilgilerin kopyaları
    public string ComputerName { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string SalonName { get; set; } = "";
    public int SalonPort { get; set; }
    public decimal HourlyRate { get; set; }

    public RentalStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public long? BillableSeconds { get; set; }
    public decimal? TotalAmount { get; set; }
    public bool IsLocked { get; set; }
    public DateTime? LastRestartedAt { get; set; }
    public int Version { get; set; }

    // Kaynak kayıt sonradan arşivlendi mi?
    public bool ComputerArchived { get; set; }
    public bool CustomerArchived { get; set; }
    public bool SalonArchived { get; set; }

    public List<RentalPause> Pauses { get; set; } = new();
}
