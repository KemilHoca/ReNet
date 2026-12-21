using System.ComponentModel.DataAnnotations;
using InternetCafe.Api.Models;

namespace InternetCafe.Api.DTOs;

public class ComputerDto
{
    public long Id { get; set; }
    public long SalonId { get; set; }
    public string SalonName { get; set; } = "";
    public string Name { get; set; } = "";
    public string Processor { get; set; } = "";
    public string Ram { get; set; } = "";
    public string Gpu { get; set; } = "";
    public string Storage { get; set; } = "";
    public string Location { get; set; } = "";
    public decimal HourlyRate { get; set; }
    public int SortOrder { get; set; }
    public string SimulationUrl { get; set; } = "";

    /// <summary>Salonun portu dinlenmiyorsa simülasyon açılamaz.</summary>
    public bool IsSimulationAvailable { get; set; }

    public ComputerStatus Status { get; set; }

    /// <summary>Bitmemiş kiralama; yoksa null.</summary>
    public RentalDto? OpenRental { get; set; }
}

public class UpdateComputerRequest
{
    [Required(ErrorMessage = "Bilgisayar adı zorunludur.")]
    [StringLength(80, ErrorMessage = "Bilgisayar adı en fazla 80 karakter olabilir.")]
    public string Name { get; set; } = "";

    [StringLength(100, ErrorMessage = "İşlemci en fazla 100 karakter olabilir.")]
    public string? Processor { get; set; }

    [StringLength(100, ErrorMessage = "RAM en fazla 100 karakter olabilir.")]
    public string? Ram { get; set; }

    [StringLength(100, ErrorMessage = "Ekran kartı en fazla 100 karakter olabilir.")]
    public string? Gpu { get; set; }

    [StringLength(100, ErrorMessage = "Depolama en fazla 100 karakter olabilir.")]
    public string? Storage { get; set; }

    [StringLength(100, ErrorMessage = "Konum en fazla 100 karakter olabilir.")]
    public string? Location { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Saatlik ücret 0,01 ile 100.000 TL arasında olmalıdır.")]
    public decimal HourlyRate { get; set; }
}

public class CreateComputerRequest : UpdateComputerRequest
{
    [Range(1, long.MaxValue, ErrorMessage = "Salon seçmelisiniz.")]
    public long SalonId { get; set; }
}

public class MoveComputerRequest
{
    [Range(1, long.MaxValue, ErrorMessage = "Salon seçmelisiniz.")]
    public long SalonId { get; set; }
}

public class ReorderComputersRequest
{
    public long SalonId { get; set; }

    /// <summary>Salondaki bütün bilgisayarların yeni sırası.</summary>
    [Required, MinLength(1, ErrorMessage = "Sıralama listesi boş olamaz.")]
    public List<long> ComputerIds { get; set; } = new();
}

public class BulkPriceRequest
{
    [Required, MinLength(1, ErrorMessage = "En az bir bilgisayar seçmelisiniz.")]
    public List<long> ComputerIds { get; set; } = new();

    [Range(0.01, 100000, ErrorMessage = "Saatlik ücret 0,01 ile 100.000 TL arasında olmalıdır.")]
    public decimal HourlyRate { get; set; }
}

public class SimulationUrlDto
{
    public string Url { get; set; } = "";
    public bool IsAvailable { get; set; }
}
