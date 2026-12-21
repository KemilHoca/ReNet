using InternetCafe.Api.Data;
using Npgsql;

namespace InternetCafe.Api.Repositories;

public class SettingsRepository
{
    private readonly Database _database;

    public SettingsRepository(Database database)
    {
        _database = database;
    }

    public async Task<decimal> GetDefaultHourlyRateAsync()
    {
        object? rate = await _database.ScalarAsync("SELECT default_hourly_rate FROM app_settings WHERE id = 1");
        return rate == null ? 60m : (decimal)rate;
    }

    public Task UpdateDefaultHourlyRateAsync(decimal hourlyRate)
    {
        const string sql = """
            INSERT INTO app_settings (id, default_hourly_rate) VALUES (1, @rate)
            ON CONFLICT (id) DO UPDATE SET default_hourly_rate = @rate, updated_at = now()
            """;
        return _database.ExecuteAsync(sql, new NpgsqlParameter("rate", hourlyRate));
    }
}
