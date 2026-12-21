using System.ComponentModel.DataAnnotations;

namespace InternetCafe.Api.DTOs;

public class SalonDto
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string SalonType { get; set; } = "";
    public string Address { get; set; } = "";
    public int Port { get; set; }
    public string Description { get; set; } = "";
    public int ComputerCount { get; set; }

    /// <summary>Salon portu şu anda gerçekten dinleniyor mu?</summary>
    public bool IsHostRunning { get; set; }
}

public class SaveSalonRequest
{
    [Required(ErrorMessage = "Salon adı zorunludur.")]
    [StringLength(80, ErrorMessage = "Salon adı en fazla 80 karakter olabilir.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Salon türü zorunludur.")]
    [StringLength(80, ErrorMessage = "Salon türü en fazla 80 karakter olabilir.")]
    public string SalonType { get; set; } = "";

    /// <summary>Yalnızca http://localhost:PORT biçimi kabul edilir.</summary>
    /// <example>http://localhost:5204</example>
    [Required(ErrorMessage = "Localhost adresi zorunludur.")]
    public string Address { get; set; } = "";

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string? Description { get; set; }
}
