using InternetCafe.Api.DTOs;
using InternetCafe.Api.Exceptions;
using InternetCafe.Api.Models;
using InternetCafe.Api.Repositories;

namespace InternetCafe.Api.Services;

public class SalonService
{
    private readonly SalonRepository _salonRepository;
    private readonly SalonPortHostManager _hostManager;
    private readonly AllowedOriginService _allowedOriginService;

    public SalonService(
        SalonRepository salonRepository,
        SalonPortHostManager hostManager,
        AllowedOriginService allowedOriginService)
    {
        _salonRepository = salonRepository;
        _hostManager = hostManager;
        _allowedOriginService = allowedOriginService;
    }

    public async Task<List<SalonDto>> GetAllAsync()
    {
        List<Salon> salons = await _salonRepository.GetAllAsync();
        return salons.Select(ToDto).ToList();
    }

    public async Task<SalonDto> GetByIdAsync(long id)
    {
        Salon salon = await FindSalonAsync(id);
        return ToDto(salon);
    }

    public async Task<SalonDto> GetByPortAsync(int port)
    {
        Salon? salon = await _salonRepository.GetByPortAsync(port);
        if (salon == null)
        {
            throw new NotFoundException($"{port} portuna bağlı aktif salon yok.");
        }

        return ToDto(salon);
    }

    /// <summary>
    /// Önce portu gerçekten açar, sonra salonu kaydeder.
    /// Kayıt başarısız olursa açılan port geri kapatılır.
    /// </summary>
    public async Task<SalonDto> CreateAsync(SaveSalonRequest request)
    {
        Salon salon = ToModel(request);
        await EnsurePortIsFreeAsync(salon.Port, null);
        await _hostManager.StartAsync(salon.Port);

        try
        {
            salon.Id = await _salonRepository.CreateAsync(salon);
        }
        catch
        {
            await StopIfUnusedAsync(salon.Port);
            throw;
        }

        return await GetByIdAsync(salon.Id);
    }

    /// <summary>Port değiştiyse önce yeni port açılır, kayıttan sonra eski port kapatılır.</summary>
    public async Task<SalonDto> UpdateAsync(long id, SaveSalonRequest request)
    {
        Salon currentSalon = await FindSalonAsync(id);
        Salon updatedSalon = ToModel(request);
        updatedSalon.Id = id;

        bool portChanged = currentSalon.Port != updatedSalon.Port;
        if (portChanged)
        {
            await EnsurePortIsFreeAsync(updatedSalon.Port, id);
            await _hostManager.StartAsync(updatedSalon.Port);
        }

        try
        {
            bool updated = await _salonRepository.UpdateAsync(updatedSalon);
            if (!updated)
            {
                throw SalonNotFound();
            }
        }
        catch
        {
            if (portChanged)
            {
                await StopIfUnusedAsync(updatedSalon.Port);
            }

            throw;
        }

        if (portChanged)
        {
            await _hostManager.StopAsync(currentSalon.Port);
        }

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(long id)
    {
        Salon salon = await FindSalonAsync(id);

        bool archived = await _salonRepository.ArchiveAsync(id);
        if (!archived)
        {
            throw new ConflictException(
                "Bilgisayarı bulunan salon silinemez. Önce bilgisayarları taşıyın veya silin.");
        }

        await _hostManager.StopAsync(salon.Port);
    }

    /// <summary>Açılışta dolu olduğu için başlatılamayan portu yeniden dener.</summary>
    public async Task<SalonDto> StartHostAsync(long id)
    {
        Salon salon = await FindSalonAsync(id);
        await _hostManager.StartAsync(salon.Port);
        return ToDto(salon);
    }

    private async Task EnsurePortIsFreeAsync(int port, long? ownSalonId)
    {
        if (_allowedOriginService.IsReservedPort(port))
        {
            throw new ConflictException($"{port} portu yönetim paneli veya API tarafından kullanılıyor.");
        }

        Salon? otherSalon = await _salonRepository.GetByPortAsync(port);
        if (otherSalon != null && otherSalon.Id != ownSalonId)
        {
            throw new ConflictException($"{port} portu '{otherSalon.Name}' tarafından kullanılıyor.");
        }
    }

    /// <summary>Kayıt başarısız olduğunda portu kapatır; port bu sırada başka salona verildiyse dokunmaz.</summary>
    private async Task StopIfUnusedAsync(int port)
    {
        Salon? owner = await _salonRepository.GetByPortAsync(port);
        if (owner == null)
        {
            await _hostManager.StopAsync(port);
        }
    }

    private async Task<Salon> FindSalonAsync(long id)
    {
        Salon? salon = await _salonRepository.GetByIdAsync(id);
        return salon ?? throw SalonNotFound();
    }

    private static NotFoundException SalonNotFound()
    {
        return new NotFoundException("Salon bulunamadı.");
    }

    private static Salon ToModel(SaveSalonRequest request)
    {
        return new Salon
        {
            Name = request.Name.Trim(),
            SalonType = request.SalonType.Trim(),
            Port = SalonAddress.ParsePort(request.Address),
            Description = request.Description?.Trim() ?? ""
        };
    }

    private SalonDto ToDto(Salon salon)
    {
        return new SalonDto
        {
            Id = salon.Id,
            Name = salon.Name,
            SalonType = salon.SalonType,
            Address = SalonAddress.BuildSalonUrl(salon.Port),
            Port = salon.Port,
            Description = salon.Description,
            ComputerCount = salon.ComputerCount,
            IsHostRunning = _hostManager.IsRunning(salon.Port)
        };
    }
}
