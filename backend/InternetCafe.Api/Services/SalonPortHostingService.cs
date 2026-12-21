using InternetCafe.Api.Data;
using InternetCafe.Api.Exceptions;
using InternetCafe.Api.Models;
using InternetCafe.Api.Repositories;
using Npgsql;

namespace InternetCafe.Api.Services;

/// <summary>
/// Backend açılırken veritabanındaki aktif salonların portlarını açar, kapanırken hepsini kapatır.
/// Veritabanına ulaşılamazsa belirli aralıklarla yeniden dener.
/// </summary>
public class SalonPortHostingService : BackgroundService
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(10);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly SalonPortHostManager _hostManager;
    private readonly ILogger<SalonPortHostingService> _logger;

    public SalonPortHostingService(
        IServiceScopeFactory scopeFactory,
        SalonPortHostManager hostManager,
        ILogger<SalonPortHostingService> logger)
    {
        _scopeFactory = scopeFactory;
        _hostManager = hostManager;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await StartAllSalonsAsync();
                return;
            }
            catch (Exception exception) when (exception is NpgsqlException or DatabaseNotConfiguredException)
            {
                _logger.LogWarning("Salon portları açılamadı, yeniden denenecek: {Message}", exception.Message);
                await Task.Delay(RetryDelay, stoppingToken);
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        await _hostManager.StopAllAsync();
    }

    private async Task StartAllSalonsAsync()
    {
        using IServiceScope scope = _scopeFactory.CreateScope();
        SalonRepository salonRepository = scope.ServiceProvider.GetRequiredService<SalonRepository>();
        List<Salon> salons = await salonRepository.GetAllAsync();

        foreach (Salon salon in salons)
        {
            try
            {
                await _hostManager.StartAsync(salon.Port);
            }
            catch (ConflictException exception)
            {
                // Bir portun dolu olması diğer salonları engellememeli. Arayüz bu salonu "Port kapalı" gösterir.
                _logger.LogError("{Salon} açılamadı: {Message}", salon.Name, exception.Message);
            }
        }
    }
}
