using Npgsql;

namespace InternetCafe.Api.Data;

/// <summary>
/// PostgreSQL bağlantılarını açar ve tekrar eden okuma/yazma kodunu kısaltır.
/// Repository sınıfları veritabanına yalnızca bu sınıf üzerinden erişir.
/// </summary>
public class Database
{
    private readonly NpgsqlDataSource? _dataSource;

    public Database(IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString("Default");

        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            _dataSource = NpgsqlDataSource.Create(connectionString);
        }
    }

    public async Task<NpgsqlConnection> OpenConnectionAsync()
    {
        if (_dataSource == null)
        {
            throw new DatabaseNotConfiguredException();
        }

        return await _dataSource.OpenConnectionAsync();
    }

    /// <summary>Sorguyu çalıştırır ve her satırı map fonksiyonuyla nesneye çevirir.</summary>
    public async Task<List<T>> QueryAsync<T>(
        string sql,
        Func<NpgsqlDataReader, T> map,
        params NpgsqlParameter[] parameters)
    {
        await using NpgsqlConnection connection = await OpenConnectionAsync();
        await using NpgsqlCommand command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);

        List<T> items = new List<T>();
        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(map(reader));
        }

        return items;
    }

    /// <summary>İlk satırı döndürür; satır yoksa null döner.</summary>
    public async Task<T?> QuerySingleAsync<T>(
        string sql,
        Func<NpgsqlDataReader, T> map,
        params NpgsqlParameter[] parameters) where T : class
    {
        List<T> items = await QueryAsync(sql, map, parameters);
        return items.FirstOrDefault();
    }

    /// <summary>Tek bir değer döndüren sorgular içindir (COUNT, SUM, RETURNING id...).</summary>
    public async Task<object?> ScalarAsync(string sql, params NpgsqlParameter[] parameters)
    {
        await using NpgsqlConnection connection = await OpenConnectionAsync();
        await using NpgsqlCommand command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);

        object? value = await command.ExecuteScalarAsync();
        return value is DBNull ? null : value;
    }

    /// <summary>INSERT/UPDATE/DELETE çalıştırır, etkilenen satır sayısını döndürür.</summary>
    public async Task<int> ExecuteAsync(string sql, params NpgsqlParameter[] parameters)
    {
        await using NpgsqlConnection connection = await OpenConnectionAsync();
        await using NpgsqlCommand command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        return await command.ExecuteNonQueryAsync();
    }
}

/// <summary>Bağlantı bilgisi User Secrets içinde tanımlanmamış.</summary>
public class DatabaseNotConfiguredException : Exception
{
    public DatabaseNotConfiguredException()
        : base("Veritabanı bağlantısı tanımlı değil. README'deki 'Supabase kurulumu' adımlarını uygulayın.") { }
}
