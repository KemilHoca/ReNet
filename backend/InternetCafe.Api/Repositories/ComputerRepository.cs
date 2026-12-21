using InternetCafe.Api.Data;
using InternetCafe.Api.Models;
using Npgsql;

namespace InternetCafe.Api.Repositories;

public class ComputerRepository
{
    private const string SelectComputer = """
        SELECT c.id, c.salon_id, s.name AS salon_name, s.port AS salon_port, c.name, c.processor, c.ram,
               c.gpu, c.storage, c.location, c.hourly_rate, c.sort_order, c.created_at
        FROM computers c
        JOIN salons s ON s.id = c.salon_id
        WHERE c.deleted_at IS NULL
        """;

    // Bilgisayarda bitmemiş kiralama olmadığını kontrol eden ortak koşul
    private const string HasNoOpenRental = """
        NOT EXISTS (SELECT 1 FROM rentals r
                    WHERE r.computer_id = computers.id
                      AND r.status IN ('Active', 'Paused', 'AwaitingPayment'))
        """;

    private readonly Database _database;

    public ComputerRepository(Database database)
    {
        _database = database;
    }

    public Task<List<Computer>> GetAllAsync()
    {
        return _database.QueryAsync(SelectComputer + " ORDER BY c.salon_id, c.sort_order, c.id", Map);
    }

    public Task<List<Computer>> GetBySalonAsync(long salonId)
    {
        return _database.QueryAsync(
            SelectComputer + " AND c.salon_id = @salonId ORDER BY c.sort_order, c.id",
            Map,
            new NpgsqlParameter("salonId", salonId));
    }

    public Task<Computer?> GetByIdAsync(long id)
    {
        return _database.QuerySingleAsync(SelectComputer + " AND c.id = @id", Map, new NpgsqlParameter("id", id));
    }

    /// <summary>Bilgisayarı salon sıralamasının sonuna ekler. Salon yoksa null döner.</summary>
    public async Task<long?> CreateAsync(Computer computer)
    {
        // FOR SHARE: ekleme sürerken salonun silinmesini engeller.
        const string sql = """
            INSERT INTO computers (salon_id, name, processor, ram, gpu, storage, location, hourly_rate, sort_order)
            SELECT s.id, @name, @processor, @ram, @gpu, @storage, @location, @hourlyRate,
                   (SELECT coalesce(max(sort_order), 0) + 1 FROM computers
                    WHERE salon_id = @salonId AND deleted_at IS NULL)
            FROM salons s
            WHERE s.id = @salonId AND s.deleted_at IS NULL
            FOR SHARE OF s
            RETURNING id
            """;
        object? id = await _database.ScalarAsync(sql, CreateParameters(computer));
        return (long?)id;
    }

    public async Task<bool> UpdateAsync(Computer computer)
    {
        const string sql = """
            UPDATE computers
            SET name = @name, processor = @processor, ram = @ram, gpu = @gpu,
                storage = @storage, location = @location, hourly_rate = @hourlyRate
            WHERE id = @id AND deleted_at IS NULL
            """;
        return await _database.ExecuteAsync(sql, CreateParameters(computer)) > 0;
    }

    /// <summary>Bilgisayarı arşivler. Açık kiralama varsa false döner.</summary>
    public Task<bool> ArchiveAsync(long id)
    {
        string sql = $"""
            UPDATE computers SET deleted_at = now()
            WHERE id = @id AND deleted_at IS NULL AND {HasNoOpenRental}
            """;
        return ExecuteWithComputerLockAsync(id, sql, new NpgsqlParameter("id", id));
    }

    /// <summary>Bilgisayarı yeni salonun sonuna taşır. Açık kiralama varsa veya salon yoksa false döner.</summary>
    public Task<bool> MoveAsync(long id, long targetSalonId)
    {
        string sql = $"""
            WITH target AS (
                SELECT id FROM salons WHERE id = @salonId AND deleted_at IS NULL FOR SHARE
            )
            UPDATE computers
            SET salon_id = target.id,
                sort_order = (SELECT coalesce(max(o.sort_order), 0) + 1 FROM computers o
                              WHERE o.salon_id = @salonId AND o.deleted_at IS NULL)
            FROM target
            WHERE computers.id = @id AND computers.deleted_at IS NULL AND {HasNoOpenRental}
            """;
        return ExecuteWithComputerLockAsync(
            id, sql, new NpgsqlParameter("id", id), new NpgsqlParameter("salonId", targetSalonId));
    }

    /// <summary>Listedeki sıraya göre sort_order değerlerini 1'den başlayarak yazar.</summary>
    public Task ReorderAsync(long salonId, long[] computerIds)
    {
        const string sql = """
            UPDATE computers
            SET sort_order = ordered.position
            FROM unnest(@ids) WITH ORDINALITY AS ordered(id, position)
            WHERE computers.id = ordered.id AND computers.salon_id = @salonId
            """;
        return _database.ExecuteAsync(
            sql, new NpgsqlParameter("ids", computerIds), new NpgsqlParameter("salonId", salonId));
    }

    /// <summary>Seçilen bilgisayarların ücretini günceller. Biri bile bulunamazsa hiçbirini değiştirmez.</summary>
    public async Task<bool> UpdatePricesAsync(long[] computerIds, decimal hourlyRate)
    {
        const string sql = """
            UPDATE computers SET hourly_rate = @hourlyRate
            WHERE id = ANY(@ids) AND deleted_at IS NULL
              AND (SELECT count(*) FROM computers WHERE id = ANY(@ids) AND deleted_at IS NULL) = @expectedCount
            """;
        int updated = await _database.ExecuteAsync(
            sql,
            new NpgsqlParameter("ids", computerIds),
            new NpgsqlParameter("hourlyRate", hourlyRate),
            new NpgsqlParameter("expectedCount", (long)computerIds.Length));
        return updated == computerIds.Length;
    }

    /// <summary>
    /// Önce bilgisayar satırını kilitler, sonra komutu çalıştırır.
    /// Böylece "kiralama var mı?" kontrolü ile işlem arasında yeni kiralama başlayamaz.
    /// </summary>
    private async Task<bool> ExecuteWithComputerLockAsync(long id, string sql, params NpgsqlParameter[] parameters)
    {
        await using NpgsqlConnection connection = await _database.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        await using NpgsqlCommand lockCommand = new NpgsqlCommand(
            "SELECT id FROM computers WHERE id = @id FOR UPDATE", connection, transaction);
        lockCommand.Parameters.AddWithValue("id", id);
        await lockCommand.ExecuteScalarAsync();

        await using NpgsqlCommand command = new NpgsqlCommand(sql, connection, transaction);
        command.Parameters.AddRange(parameters);
        int updated = await command.ExecuteNonQueryAsync();

        await transaction.CommitAsync();
        return updated > 0;
    }

    private static NpgsqlParameter[] CreateParameters(Computer computer)
    {
        return new[]
        {
            new NpgsqlParameter("id", computer.Id),
            new NpgsqlParameter("salonId", computer.SalonId),
            new NpgsqlParameter("name", computer.Name),
            new NpgsqlParameter("processor", computer.Processor),
            new NpgsqlParameter("ram", computer.Ram),
            new NpgsqlParameter("gpu", computer.Gpu),
            new NpgsqlParameter("storage", computer.Storage),
            new NpgsqlParameter("location", computer.Location),
            new NpgsqlParameter("hourlyRate", computer.HourlyRate)
        };
    }

    private static Computer Map(NpgsqlDataReader reader)
    {
        return new Computer
        {
            Id = reader.GetLong("id"),
            SalonId = reader.GetLong("salon_id"),
            SalonName = reader.GetText("salon_name"),
            SalonPort = reader.GetInt("salon_port"),
            Name = reader.GetText("name"),
            Processor = reader.GetText("processor"),
            Ram = reader.GetText("ram"),
            Gpu = reader.GetText("gpu"),
            Storage = reader.GetText("storage"),
            Location = reader.GetText("location"),
            HourlyRate = reader.GetMoney("hourly_rate"),
            SortOrder = reader.GetInt("sort_order"),
            CreatedAt = reader.GetUtc("created_at")
        };
    }
}
