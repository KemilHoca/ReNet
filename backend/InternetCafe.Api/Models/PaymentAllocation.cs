namespace InternetCafe.Api.Models;

/// <summary>Bir ödemenin hangi kiralamayı kapattığını gösterir.</summary>
public class PaymentAllocation
{
    public long PaymentId { get; set; }
    public long RentalId { get; set; }
    public decimal Amount { get; set; }
    public string ComputerName { get; set; } = "";
    public string SalonName { get; set; } = "";
    public DateTime StartedAt { get; set; }
}
