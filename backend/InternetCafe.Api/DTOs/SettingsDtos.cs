using System.ComponentModel.DataAnnotations;

namespace InternetCafe.Api.DTOs;

public class SettingsDto
{
    /// <summary>Yeni bilgisayar eklenirken önerilen saatlik ücret (TL).</summary>
    [Range(0.01, 100000, ErrorMessage = "Saatlik ücret 0,01 ile 100.000 TL arasında olmalıdır.")]
    public decimal DefaultHourlyRate { get; set; }
}
