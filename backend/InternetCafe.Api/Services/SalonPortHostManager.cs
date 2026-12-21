using System.Collections.Concurrent;
using System.Net.NetworkInformation;
using InternetCafe.Api.Exceptions;
using Microsoft.Extensions.FileProviders;

namespace InternetCafe.Api.Services;

/// <summary>
/// Her salon portu için ayrı ve küçük bir Kestrel web sunucusu başlatır.
/// Sunucular aynı süreçte çalışır, yalnızca localhost'u dinler ve hepsi aynı frontend/dist
/// klasörünü sunar. Açılan sayfa, bulunduğu porttan hangi salona ait olduğunu API'ye sorar
/// (GET /api/salons/resolve-port/{port}).
/// </summary>
public class SalonPortHostManager
{
    private static readonly TimeSpan StopTimeout = TimeSpan.FromSeconds(3);

    private readonly ConcurrentDictionary<int, WebApplication> _hosts = new();

    // Başlatma ve durdurma işlemlerinin aynı anda çalışmasını önler.
    private readonly SemaphoreSlim _lock = new(1, 1);

    private readonly string _frontendFolder;
    private readonly ILogger<SalonPortHostManager> _logger;

    public SalonPortHostManager(
        IConfiguration configuration,
        IWebHostEnvironment environment,
        ILogger<SalonPortHostManager> logger)
    {
        string relativeFolder = configuration["FrontendDistPath"] ?? "../../frontend/dist";
        _frontendFolder = Path.GetFullPath(Path.Combine(environment.ContentRootPath, relativeFolder));
        _logger = logger;
    }

    public bool IsRunning(int port)
    {
        return _hosts.ContainsKey(port);
    }

    /// <summary>Portu dinlemeye başlar. Port başka bir programdaysa ConflictException fırlatır.</summary>
    public async Task StartAsync(int port)
    {
        await _lock.WaitAsync();
        try
        {
            if (IsRunning(port))
            {
                return;
            }

            if (IsPortUsedByAnotherProgram(port))
            {
                throw CreatePortInUseException(port);
            }

            WebApplication host = BuildHost(port);
            try
            {
                await host.StartAsync();
            }
            catch (Exception exception)
            {
                // Kontrolden sonra port kapılmış veya Windows tarafından ayrılmış olabilir.
                await host.DisposeAsync();
                _logger.LogWarning(exception, "Salon portu {Port} açılamadı.", port);
                throw CreatePortInUseException(port);
            }

            _hosts[port] = host;
            _logger.LogInformation("Salon portu açıldı: http://localhost:{Port}", port);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task StopAsync(int port)
    {
        await _lock.WaitAsync();
        try
        {
            if (!_hosts.TryRemove(port, out WebApplication? host))
            {
                return;
            }

            using CancellationTokenSource timeout = new CancellationTokenSource(StopTimeout);
            await host.StopAsync(timeout.Token);
            await host.DisposeAsync();
            _logger.LogInformation("Salon portu kapatıldı: {Port}", port);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task StopAllAsync()
    {
        foreach (int port in _hosts.Keys)
        {
            await StopAsync(port);
        }
    }

    private WebApplication BuildHost(int port)
    {
        // Boş builder ana uygulamanın ayarlarını okumaz; böylece yalnızca verilen port dinlenir.
        WebApplicationBuilder builder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions());
        builder.WebHost.UseKestrelCore();
        builder.WebHost.ConfigureKestrel(options =>
        {
            options.AddServerHeader = false;
            options.ListenLocalhost(port);
        });

        WebApplication host = builder.Build();

        // Klasör henüz yoksa oluşturulur; "npm run build" sonrasında dosyalar kendiliğinden sunulur.
        Directory.CreateDirectory(_frontendFolder);
        host.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(_frontendFolder)
        });

        // Dosya olmayan adresler (/computer/5 gibi) React Router'a bırakılır.
        host.Run(SendIndexPageAsync);
        return host;
    }

    private async Task SendIndexPageAsync(HttpContext context)
    {
        // Eksik bir .js/.css dosyası yerine HTML göndermek hatayı gizler.
        if (Path.HasExtension(context.Request.Path))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        context.Response.ContentType = "text/html; charset=utf-8";
        context.Response.Headers.CacheControl = "no-cache";

        string indexPath = Path.Combine(_frontendFolder, "index.html");
        if (!File.Exists(indexPath))
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            await context.Response.WriteAsync("Arayüz derlenmemiş. frontend klasöründe 'npm run build' çalıştırın.");
            return;
        }

        await context.Response.SendFileAsync(indexPath);
    }

    /// <summary>
    /// Windows'ta bir program 0.0.0.0:PORT dinlerken 127.0.0.1:PORT açılabilir.
    /// Bu gizli çakışmayı yakalamak için işletim sisteminin dinleyici listesine de bakılır.
    /// </summary>
    private static bool IsPortUsedByAnotherProgram(int port)
    {
        IPGlobalProperties network = IPGlobalProperties.GetIPGlobalProperties();
        return network.GetActiveTcpListeners().Any(endpoint => endpoint.Port == port);
    }

    private static ConflictException CreatePortInUseException(int port)
    {
        return new ConflictException($"Salon portu ({port}) başka bir uygulama tarafından kullanılıyor.");
    }
}
