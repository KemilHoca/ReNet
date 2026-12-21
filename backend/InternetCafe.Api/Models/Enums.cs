namespace InternetCafe.Api.Models;

/// <summary>Kiralamanın yaşam döngüsü.</summary>
public enum RentalStatus
{
    /// <summary>Süre ve ücret işliyor.</summary>
    Active,
    /// <summary>Yönetici süreyi duraklattı.</summary>
    Paused,
    /// <summary>Oturum bitti, tutar kesinleşti, tahsilat bekleniyor.</summary>
    AwaitingPayment,
    /// <summary>Ödeme alındı veya borç yazıldı.</summary>
    Completed,
    /// <summary>Kiralama ücretsiz olarak iptal edildi.</summary>
    Cancelled
}

public enum PaymentStatus
{
    None,
    Paid,
    Debt
}

public enum PaymentMethod
{
    Cash,
    Card
}

/// <summary>Bilgisayarın üç ana durumu. Kilit ekranı ayrı bir durum değildir.</summary>
public enum ComputerStatus
{
    Off,
    InUse,
    Paused
}
