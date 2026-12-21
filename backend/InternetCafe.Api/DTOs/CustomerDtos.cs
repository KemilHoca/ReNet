using System.ComponentModel.DataAnnotations;

namespace InternetCafe.Api.DTOs;

public class CustomerDto
{
    public long Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal TotalDebt { get; set; }
    public int RentalCount { get; set; }
    public bool HasOpenRental { get; set; }
}

public class UpdateCustomerRequest
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(60, ErrorMessage = "Ad en fazla 60 karakter olabilir.")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(60, ErrorMessage = "Soyad en fazla 60 karakter olabilir.")]
    public string LastName { get; set; } = "";

    [RegularExpression(@"^\+?[0-9 ()\-]{7,20}$", ErrorMessage = "Telefon numarası geçersiz.")]
    public string? Phone { get; set; }
}

public class CreateCustomerRequest : UpdateCustomerRequest
{
    /// <summary>Aynı ad, soyad ve telefonla kayıt varken yine de yeni kayıt açılsın mı?</summary>
    public bool AllowDuplicate { get; set; }
}
