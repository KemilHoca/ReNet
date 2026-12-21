namespace InternetCafe.Api.DTOs;

public class DashboardSummaryDto
{
    public int TotalComputers { get; set; }
    public int InUseComputers { get; set; }
    public int OffComputers { get; set; }
    public int PausedComputers { get; set; }
    public decimal TodayBilled { get; set; }
    public decimal TodayCollected { get; set; }
    public decimal TodayCash { get; set; }
    public decimal TodayCard { get; set; }

    /// <summary>Bütün müşterilerin ödenmemiş borç toplamı.</summary>
    public decimal OutstandingDebt { get; set; }
    public List<SalonDistributionDto> Salons { get; set; } = new();
}

public class SalonDistributionDto
{
    public long SalonId { get; set; }
    public string SalonName { get; set; } = "";
    public int TotalComputers { get; set; }
    public int InUseComputers { get; set; }
    public int PausedComputers { get; set; }
    public int OffComputers { get; set; }
}
