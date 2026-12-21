using InternetCafe.Api.DTOs;
using InternetCafe.Api.Exceptions;
using InternetCafe.Api.Models;
using InternetCafe.Api.Repositories;
using Microsoft.AspNetCore.Identity;

namespace InternetCafe.Api.Services;

public class AuthService
{
    // Yalnızca ilk kurulum içindir. İlk girişte değiştirilmesi zorunludur.
    private const string FirstUsername = "admin";
    private const string FirstPassword = "Admin123!";

    private readonly AdminUserRepository _adminUserRepository;
    private readonly PasswordHasher<AdminUser> _passwordHasher = new();

    public AuthService(AdminUserRepository adminUserRepository)
    {
        _adminUserRepository = adminUserRepository;
    }

    /// <summary>Bilgiler doğruysa yöneticiyi, değilse null döndürür.</summary>
    public async Task<AdminUser?> ValidateLoginAsync(string username, string password)
    {
        string cleanUsername = username.Trim();
        AdminUser? admin = await _adminUserRepository.GetByUsernameAsync(cleanUsername);

        if (admin == null)
        {
            await CreateFirstAdminIfMissingAsync();
            admin = await _adminUserRepository.GetByUsernameAsync(cleanUsername);
        }

        if (admin == null || !IsPasswordCorrect(admin, password))
        {
            return null;
        }

        return admin;
    }

    public async Task<AdminUser> ChangePasswordAsync(string username, ChangePasswordRequest request)
    {
        AdminUser? admin = await _adminUserRepository.GetByUsernameAsync(username);
        if (admin == null)
        {
            throw new NotFoundException("Yönetici hesabı bulunamadı.");
        }

        if (!IsPasswordCorrect(admin, request.CurrentPassword))
        {
            throw new InvalidInputException("Mevcut şifre yanlış.");
        }

        if (request.NewPassword == request.CurrentPassword)
        {
            throw new InvalidInputException("Yeni şifre mevcut şifreden farklı olmalıdır.");
        }

        string newHash = _passwordHasher.HashPassword(admin, request.NewPassword);
        await _adminUserRepository.UpdatePasswordAsync(admin.Id, newHash);
        admin.MustChangePassword = false;
        return admin;
    }

    private bool IsPasswordCorrect(AdminUser admin, string password)
    {
        PasswordVerificationResult result = _passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, password);
        return result != PasswordVerificationResult.Failed;
    }

    private async Task CreateFirstAdminIfMissingAsync()
    {
        string hash = _passwordHasher.HashPassword(new AdminUser(), FirstPassword);
        await _adminUserRepository.CreateFirstAdminAsync(FirstUsername, hash);
    }
}
