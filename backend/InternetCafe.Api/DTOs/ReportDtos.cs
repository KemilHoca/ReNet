namespace InternetCafe.Api.DTOs;

public class ReportSummaryDto
{
    /// <summary>Tamamlanan kiralamalarda çıkarılan toplam tutar.</summary>
    public decimal TotalBilled { get; set; }

    /// <summary>Aralıkta gerçekten alınan para (önceki dönemlerin borç ödemeleri dahil).</summary>
    public decimal TotalCollected { get; set; }
    public decimal CashCollected { get; set; }
    public decimal CardCollected { get; set; }

    /// <summary>Aralıkta biten kiralamalardan hâlâ ödenmemiş olanlar.</summary>
    public decimal PendingDebt { get; set; }
    public long RentalCount { get; set; }
    public long TotalSeconds { get; set; }
}

public class RevenuePointDto
{
    /// <summary>Günün, haftanın (pazartesi) veya ayın ilk günü.</summary>
    public DateOnly Period { get; set; }
    public decimal TotalBilled { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal CashCollected { get; set; }
    public decimal CardCollected { get; set; }
}

public class ComputerUsageDto
{
    public long ComputerId { get; set; }
    public string ComputerName { get; set; } = "";
    public string SalonName { get; set; } = "";
    public bool IsArchived { get; set; }
    public long RentalCount { get; set; }
    public long TotalSeconds { get; set; }
    public decimal TotalBilled { get; set; }

    /// <summary>Toplam kullanım süresi içindeki pay (0-100).</summary>
    public decimal UsagePercent { get; set; }
}

public class CustomerDebtDto
{
    public long CustomerId { get; set; }
    public string CustomerName { get; set; } = "";
    public decimal TotalDebt { get; set; }
    public List<RentalDto> Rentals { get; set; } = new();
}
