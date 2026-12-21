using InternetCafe.Api.DTOs;
using InternetCafe.Api.Repositories;

namespace InternetCafe.Api.Services;

public class SettingsService
{
    private readonly SettingsRepository _settingsRepository;

    public SettingsService(SettingsRepository settingsRepository)
    {
        _settingsRepository = settingsRepository;
    }

    public async Task<SettingsDto> GetAsync()
    {
        decimal rate = await _settingsRepository.GetDefaultHourlyRateAsync();
        return new SettingsDto { DefaultHourlyRate = rate };
    }

    public async Task<SettingsDto> UpdateAsync(SettingsDto request)
    {
        await _settingsRepository.UpdateDefaultHourlyRateAsync(request.DefaultHourlyRate);
        return await GetAsync();
    }
}
