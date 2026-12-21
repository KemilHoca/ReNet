namespace InternetCafe.Api.Models;

public class RentalPause
{
    public long RentalId { get; set; }
    public DateTime PausedAt { get; set; }

    /// <summary>Boşsa duraklatma hâlâ sürüyor.</summary>
    public DateTime? ResumedAt { get; set; }
}
