using System.Text.RegularExpressions;
using InternetCafe.Api.Exceptions;

namespace InternetCafe.Api.Services;

/// <summary>Salon adresini doğrular ve salon/bilgisayar bağlantılarını üretir.</summary>
public static class SalonAddress
{
    private const int MinPort = 1024;
    private const int MaxPort = 65535;

    // Tarayıcıların güvenlik nedeniyle açmayı reddettiği portlar (ERR_UNSAFE_PORT)
    private static readonly int[] BrowserBlockedPorts =
    {
        1719, 1720, 1723, 2049, 3659, 4045, 4190, 5060, 5061, 6000, 6566,
        6665, 6666, 6667, 6668, 6669, 6679, 6697, 10080
    };

    /// <summary>"http://localhost:5204" metninden 5204 değerini çıkarır. Başka biçimleri reddeder.</summary>
    public static int ParsePort(string address)
    {
        Match match = Regex.Match(address.Trim(), "^http://localhost:([0-9]{1,5})/?$", RegexOptions.IgnoreCase);
        if (!match.Success)
        {
            throw new InvalidInputException("Adres http://localhost:PORT biçiminde olmalıdır. Örnek: http://localhost:5204");
        }

        int port = int.Parse(match.Groups[1].Value);
        if (port < MinPort || port > MaxPort)
        {
            throw new InvalidInputException($"Port {MinPort} ile {MaxPort} arasında olmalıdır.");
        }

        if (BrowserBlockedPorts.Contains(port))
        {
            throw new InvalidInputException($"{port} portu tarayıcılar tarafından engellenir. Başka bir port seçin.");
        }

        return port;
    }

    public static string BuildSalonUrl(int port)
    {
        return $"http://localhost:{port}";
    }

    public static string BuildComputerUrl(int port, long computerId)
    {
        return $"{BuildSalonUrl(port)}/computer/{computerId}";
    }
}
