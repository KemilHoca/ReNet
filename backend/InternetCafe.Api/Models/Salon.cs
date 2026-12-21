namespace InternetCafe.Api.Models;

public class Salon
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string SalonType { get; set; } = "";
    public int Port { get; set; }
    public string Description { get; set; } = "";
    public DateTime CreatedAt { get; set; }

    /// <summary>Aktif bilgisayar sayısı (sorguda hesaplanır).</summary>
    public int ComputerCount { get; set; }
}
