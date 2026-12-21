using InternetCafe.Api.Data;
using InternetCafe.Api.Exceptions;
using InternetCafe.Api.Models;
using Npgsql;

namespace InternetCafe.Api.Repositories;

public class SalonRepository
{
    private const string SelectSalon = """
        SELECT s.id, s.name, s.salon_type, s.port, s.description, s.created_at,
               (SELECT count(*)::int FROM computers c
                WHERE c.salon_id = s.id AND c.deleted_at IS NULL) AS computer_count
        FROM salons s
        WHERE s.deleted_at IS NULL
        """;

    private readonly Database _database;

    public SalonRepository(Database database)
    {
        _database = database;
    }

    public Task<List<Salon>> GetAllAsync()
    {
        return _database.QueryAsync(SelectSalon + " ORDER BY s.id", Map);
    }

    public Task<Salon?> GetByIdAsync(long id)
    {
        return _database.QuerySingleAsync(SelectSalon + " AND s.id = @id", Map, new NpgsqlParameter("id", id));
    }

    public Task<Salon?> GetByPortAsync(int port)
    {
        return _database.QuerySingleAsync(SelectSalon + " AND s.port = @port", Map, new NpgsqlParameter("port", port));
    }

    public async Task<long> CreateAsync(Salon salon)
    {
        const string sql = """
            INSERT INTO salons (name, salon_type, port, description)
            VALUES (@name, @salonType, @port, @description)
            RETURNING id
            """;
        try
        {
            object? id = await _database.ScalarAsync(sql, CreateParameters(salon));
            return (long)id!;
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw PortAlreadyUsed(salon.Port);
        }
    }

    public async Task<bool> UpdateAsync(Salon salon)
    {
        const string sql = """
            UPDATE salons
            SET name = @name, salon_type = @salonType, port = @port, description = @description
            WHERE id = @id AND deleted_at IS NULL
            """;
        try
        {
            return await _database.ExecuteAsync(sql, CreateParameters(salon)) > 0;
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw PortAlreadyUsed(salon.Port);
        }
    }

    /// <summary>Salonu arşivler. İçinde aktif bilgisayar varsa arşivlemez ve false döner.</summary>
    public async Task<bool> ArchiveAsync(long id)
    {
        await using NpgsqlConnection connection = await _database.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        // Satır kilidi, kontrol ile arşivleme arasında salona bilgisayar eklenmesini önler.
        await using NpgsqlCommand lockCommand = new NpgsqlCommand(
            "SELECT id FROM salons WHERE id = @id FOR UPDATE", connection, transaction);
        lockCommand.Parameters.AddWithValue("id", id);
        await lockCommand.ExecuteScalarAsync();

        const string sql = """
            UPDATE salons SET deleted_at = now()
            WHERE id = @id AND deleted_at IS NULL
              AND NOT EXISTS (SELECT 1 FROM computers WHERE salon_id = @id AND deleted_at IS NULL)
            """;
        await using NpgsqlCommand archiveCommand = new NpgsqlCommand(sql, connection, transaction);
        archiveCommand.Parameters.AddWithValue("id", id);
        int updated = await archiveCommand.ExecuteNonQueryAsync();

        await transaction.CommitAsync();
        return updated > 0;
    }

    private static NpgsqlParameter[] CreateParameters(Salon salon)
    {
        return new[]
        {
            new NpgsqlParameter("id", salon.Id),
            new NpgsqlParameter("name", salon.Name),
            new NpgsqlParameter("salonType", salon.SalonType),
            new NpgsqlParameter("port", salon.Port),
            new NpgsqlParameter("description", salon.Description)
        };
    }

    private static ConflictException PortAlreadyUsed(int port)
    {
        return new ConflictException($"{port} portu başka bir salon tarafından kullanılıyor.");
    }

    private static Salon Map(NpgsqlDataReader reader)
    {
        return new Salon
        {
            Id = reader.GetLong("id"),
            Name = reader.GetText("name"),
            SalonType = reader.GetText("salon_type"),
            Port = reader.GetInt("port"),
            Description = reader.GetText("description"),
            CreatedAt = reader.GetUtc("created_at"),
            ComputerCount = reader.GetInt("computer_count")
        };
    }
}
