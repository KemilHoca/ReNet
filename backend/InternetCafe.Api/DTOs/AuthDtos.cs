using System.ComponentModel.DataAnnotations;

namespace InternetCafe.Api.DTOs;

public class LoginRequest
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Şifre zorunludur.")]
    public string Password { get; set; } = "";
}

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "Mevcut şifre zorunludur.")]
    public string CurrentPassword { get; set; } = "";

    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Yeni şifre en az 8 karakter olmalıdır.")]
    public string NewPassword { get; set; } = "";

    [Compare(nameof(NewPassword), ErrorMessage = "Yeni şifre ile tekrarı aynı değil.")]
    public string NewPasswordRepeat { get; set; } = "";
}

public class CurrentUserDto
{
    public string Username { get; set; } = "";

    /// <summary>true ise şifre değiştirilmeden diğer endpoint'ler kullanılamaz.</summary>
    public bool MustChangePassword { get; set; }
}
