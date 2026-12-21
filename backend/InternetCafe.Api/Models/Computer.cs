namespace InternetCafe.Api.Models;

public class Computer
{
    public long Id { get; set; }
    public long SalonId { get; set; }
    public string SalonName { get; set; } = "";
    public int SalonPort { get; set; }
    public string Name { get; set; } = "";
    public string Processor { get; set; } = "";
    public string Ram { get; set; } = "";
    public string Gpu { get; set; } = "";
    public string Storage { get; set; } = "";
    public string Location { get; set; } = "";
    public decimal HourlyRate { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
}
