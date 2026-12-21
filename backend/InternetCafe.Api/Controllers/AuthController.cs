using System.Security.Claims;
using InternetCafe.Api.DTOs;
using InternetCafe.Api.Models;
using InternetCafe.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternetCafe.Api.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
[Authorize(Policy = AuthPolicies.SignedIn)]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Yönetici girişi yapar ve HttpOnly oturum çerezi oluşturur.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<CurrentUserDto>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(401)]
    public async Task<ActionResult<CurrentUserDto>> Login(LoginRequest request)
    {
        AdminUser? admin = await _authService.ValidateLoginAsync(request.Username, request.Password);
        if (admin == null)
        {
            return Unauthorized(new ErrorResponse { Message = "Kullanıcı adı veya şifre yanlış." });
        }

        await SignInAsync(admin);
        return Ok(ToDto(admin));
    }

    /// <summary>Oturumu kapatır.</summary>
    [HttpPost("logout")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    /// <summary>Giriş yapan yöneticiyi döndürür.</summary>
    [HttpGet("me")]
    [ProducesResponseType<CurrentUserDto>(200)]
    [ProducesResponseType<ErrorResponse>(401)]
    public ActionResult<CurrentUserDto> GetCurrentUser()
    {
        return Ok(new CurrentUserDto
        {
            Username = User.Identity!.Name!,
            MustChangePassword = User.HasClaim(AuthPolicies.MustChangePasswordClaim, "true")
        });
    }

    /// <summary>Yönetici şifresini değiştirir. İlk girişten sonra zorunludur.</summary>
    [HttpPost("change-password")]
    [ProducesResponseType<CurrentUserDto>(200)]
    [ProducesResponseType<ErrorResponse>(400)]
    [ProducesResponseType<ErrorResponse>(401)]
    public async Task<ActionResult<CurrentUserDto>> ChangePassword(ChangePasswordRequest request)
    {
        AdminUser admin = await _authService.ChangePasswordAsync(User.Identity!.Name!, request);

        // Çerezdeki "şifre değiştirilmeli" bilgisini yenilemek için yeniden oturum açılır.
        await SignInAsync(admin);
        return Ok(ToDto(admin));
    }

    private Task SignInAsync(AdminUser admin)
    {
        List<Claim> claims = new List<Claim> { new Claim(ClaimTypes.Name, admin.Username) };
        if (admin.MustChangePassword)
        {
            claims.Add(new Claim(AuthPolicies.MustChangePasswordClaim, "true"));
        }

        ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return HttpContext.SignInAsync(new ClaimsPrincipal(identity));
    }

    private static CurrentUserDto ToDto(AdminUser admin)
    {
        return new CurrentUserDto { Username = admin.Username, MustChangePassword = admin.MustChangePassword };
    }
}
