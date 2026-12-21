namespace InternetCafe.Api.Services;

/// <summary>
/// API'ye hangi sayfaların istek gönderebileceğine karar verir:
/// yönetim paneli, Swagger (API'nin kendisi) ve o anda açık olan salon portları.
/// </summary>
public class AllowedOriginService
{
    private readonly string[] _fixedOrigins;
    private readonly SalonPortHostManager _hostManager;

    public AllowedOriginService(IConfiguration configuration, SalonPortHostManager hostManager)
    {
        string adminOrigin = configuration["AdminPanelOrigin"] ?? "http://localhost:5173";
        string apiOrigin = configuration["Urls"] ?? "http://localhost:5050";
        _fixedOrigins = new[] { adminOrigin, apiOrigin };
        _hostManager = hostManager;
    }

    public bool IsAllowed(string origin)
    {
        if (_fixedOrigins.Contains(origin, StringComparer.OrdinalIgnoreCase))
        {
            return true;
        }

        bool isValidUri = Uri.TryCreate(origin, UriKind.Absolute, out Uri? uri);
        return isValidUri
            && uri!.Scheme == Uri.UriSchemeHttp
            && uri.Host == "localhost"
            && _hostManager.IsRunning(uri.Port);
    }

    /// <summary>Yönetim paneli ve API portları salona verilemez.</summary>
    public bool IsReservedPort(int port)
    {
        return _fixedOrigins.Any(origin => new Uri(origin).Port == port);
    }
}
