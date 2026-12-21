namespace InternetCafe.Api.Controllers;

public static class AuthPolicies
{
    /// <summary>Yalnızca giriş yapmış olmak yeterlidir (şifre değiştirme ekranı için).</summary>
    public const string SignedIn = "SignedIn";

    /// <summary>Çerezde bu bilgi varsa ilk şifre henüz değiştirilmemiştir.</summary>
    public const string MustChangePasswordClaim = "must_change_password";
}
