using InternetCafe.Api.DTOs;
using InternetCafe.Api.Exceptions;
using InternetCafe.Api.Models;
using InternetCafe.Api.Repositories;

namespace InternetCafe.Api.Services;

public class ComputerService
{
    private readonly ComputerRepository _computerRepository;
    private readonly SalonRepository _salonRepository;
    private readonly RentalService _rentalService;
    private readonly SalonPortHostManager _hostManager;

    public ComputerService(
        ComputerRepository computerRepository,
        SalonRepository salonRepository,
        RentalService rentalService,
        SalonPortHostManager hostManager)
    {
        _computerRepository = computerRepository;
        _salonRepository = salonRepository;
        _rentalService = rentalService;
        _hostManager = hostManager;
    }

    public async Task<List<ComputerDto>> GetAllAsync(long? salonId)
    {
        List<Computer> computers;
        if (salonId == null)
        {
            computers = await _computerRepository.GetAllAsync();
        }
        else
        {
            computers = await _computerRepository.GetBySalonAsync(salonId.Value);
        }

        List<RentalDto> openRentals = await _rentalService.GetOpenAsync();
        return computers.Select(computer => ToDto(computer, openRentals)).ToList();
    }

    public async Task<ComputerDto> GetByIdAsync(long id)
    {
        Computer computer = await FindComputerAsync(id);
        List<RentalDto> openRentals = await _rentalService.GetOpenAsync();
        return ToDto(computer, openRentals);
    }

    public async Task<ComputerDto> CreateAsync(CreateComputerRequest request)
    {
        List<Salon> salons = await _salonRepository.GetAllAsync();
        if (salons.Count == 0)
        {
            throw new ConflictException("Bilgisayar eklemek için önce salon oluşturmalısınız.");
        }

        Computer computer = ToModel(request);
        computer.SalonId = request.SalonId;

        long? id = await _computerRepository.CreateAsync(computer);
        if (id == null)
        {
            throw new NotFoundException("Seçilen salon bulunamadı.");
        }

        return await GetByIdAsync(id.Value);
    }

    /// <summary>Ücret değişikliği aktif kiralamayı etkilemez; kiralama kendi fiyat kopyasını kullanır.</summary>
    public async Task<ComputerDto> UpdateAsync(long id, UpdateComputerRequest request)
    {
        Computer computer = ToModel(request);
        computer.Id = id;

        bool updated = await _computerRepository.UpdateAsync(computer);
        if (!updated)
        {
            throw ComputerNotFound();
        }

        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(long id)
    {
        await FindComputerAsync(id);

        bool archived = await _computerRepository.ArchiveAsync(id);
        if (!archived)
        {
            throw new ConflictException("Aktif kiralama bulunan bilgisayar silinemez.");
        }
    }

    public async Task<ComputerDto> MoveAsync(long id, long targetSalonId)
    {
        Computer computer = await FindComputerAsync(id);
        if (computer.SalonId == targetSalonId)
        {
            throw new ConflictException("Bilgisayar zaten bu salonda.");
        }

        Salon? targetSalon = await _salonRepository.GetByIdAsync(targetSalonId);
        if (targetSalon == null)
        {
            throw new NotFoundException("Seçilen salon bulunamadı.");
        }

        bool moved = await _computerRepository.MoveAsync(id, targetSalonId);
        if (!moved)
        {
            throw new ConflictException("Aktif kiralama bulunan bilgisayar taşınamaz.");
        }

        return await GetByIdAsync(id);
    }

    public async Task ReorderAsync(ReorderComputersRequest request)
    {
        List<Computer> computers = await _computerRepository.GetBySalonAsync(request.SalonId);
        List<long> currentIds = computers.Select(computer => computer.Id).Order().ToList();
        List<long> requestedIds = request.ComputerIds.Order().ToList();

        // Liste salonun güncel hâliyle aynı değilse sıralama eski bir ekrandan geliyordur.
        if (!currentIds.SequenceEqual(requestedIds))
        {
            throw new ConflictException("Salonun bilgisayar listesi değişmiş. Sayfayı yenileyip tekrar deneyin.");
        }

        await _computerRepository.ReorderAsync(request.SalonId, request.ComputerIds.ToArray());
    }

    public async Task UpdatePricesAsync(BulkPriceRequest request)
    {
        long[] computerIds = request.ComputerIds.Distinct().ToArray();
        bool updated = await _computerRepository.UpdatePricesAsync(computerIds, request.HourlyRate);
        if (!updated)
        {
            throw new NotFoundException("Seçilen bilgisayarlardan biri bulunamadı. Hiçbir ücret değiştirilmedi.");
        }
    }

    public async Task<SimulationUrlDto> GetSimulationUrlAsync(long id)
    {
        Computer computer = await FindComputerAsync(id);
        return new SimulationUrlDto
        {
            Url = SalonAddress.BuildComputerUrl(computer.SalonPort, computer.Id),
            IsAvailable = _hostManager.IsRunning(computer.SalonPort)
        };
    }

    private async Task<Computer> FindComputerAsync(long id)
    {
        Computer? computer = await _computerRepository.GetByIdAsync(id);
        return computer ?? throw ComputerNotFound();
    }

    private static NotFoundException ComputerNotFound()
    {
        return new NotFoundException("Bilgisayar bulunamadı.");
    }

    /// <summary>Durum ayrıca saklanmaz; açık kiralamadan türetilir. Böylece ikisi çelişemez.</summary>
    private static ComputerStatus GetStatus(RentalDto? openRental)
    {
        if (openRental == null)
        {
            return ComputerStatus.Off;
        }

        return openRental.Status == RentalStatus.Paused ? ComputerStatus.Paused : ComputerStatus.InUse;
    }

    private static Computer ToModel(UpdateComputerRequest request)
    {
        return new Computer
        {
            Name = request.Name.Trim(),
            Processor = request.Processor?.Trim() ?? "",
            Ram = request.Ram?.Trim() ?? "",
            Gpu = request.Gpu?.Trim() ?? "",
            Storage = request.Storage?.Trim() ?? "",
            Location = request.Location?.Trim() ?? "",
            HourlyRate = request.HourlyRate
        };
    }

    private ComputerDto ToDto(Computer computer, List<RentalDto> openRentals)
    {
        RentalDto? openRental = openRentals.FirstOrDefault(rental => rental.ComputerId == computer.Id);

        return new ComputerDto
        {
            Id = computer.Id,
            SalonId = computer.SalonId,
            SalonName = computer.SalonName,
            Name = computer.Name,
            Processor = computer.Processor,
            Ram = computer.Ram,
            Gpu = computer.Gpu,
            Storage = computer.Storage,
            Location = computer.Location,
            HourlyRate = computer.HourlyRate,
            SortOrder = computer.SortOrder,
            SimulationUrl = SalonAddress.BuildComputerUrl(computer.SalonPort, computer.Id),
            IsSimulationAvailable = _hostManager.IsRunning(computer.SalonPort),
            Status = GetStatus(openRental),
            OpenRental = openRental
        };
    }
}
