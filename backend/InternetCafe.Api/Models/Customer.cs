namespace InternetCafe.Api.Models;

public class Customer
{
    public long Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>Ödenmemiş toplam borç (sorguda hesaplanır).</summary>
    public decimal TotalDebt { get; set; }
    public int RentalCount { get; set; }
    public bool HasOpenRental { get; set; }
}
