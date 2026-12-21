using InternetCafe.Api.Data;
using InternetCafe.Api.Exceptions;
using InternetCafe.Api.Models;
using Npgsql;
using NpgsqlTypes;

namespace InternetCafe.Api.Repositories;

public class RentalRepository
{
    private const string SelectRental = """
        SELECT r.*,
               c.deleted_at IS NOT NULL AS computer_archived,
               cu.deleted_at IS NOT NULL AS customer_archived,
               s.deleted_at IS NOT NULL AS salon_archived
        FROM rentals r
        JOIN computers c ON c.id = r.computer_id
        JOIN customers cu ON cu.id = r.customer_id
        JOIN salons s ON s.id = r.salon_id
        """;

    private const string PageFilter = """
        WHERE (@status IS NULL OR r.status = @status)
          AND (@computerId IS NULL OR r.computer_id = @computerId)
        """;

    private readonly Database _database;

    public RentalRepository(Database database)
    {
        _database = database;
    }

    // ---------------------------------------------------------------- Okuma

    /// <summary>Bitmemiş kiralamalar: süren, duraklatılmış ve tahsilat bekleyenler.</summary>
    public async Task<List<Rental>> GetOpenAsync()
    {
        List<Rental> rentals = await _database.QueryAsync(
            SelectRental + " WHERE r.status IN ('Active', 'Paused', 'AwaitingPayment') ORDER BY r.started_at",
            Map);
        await LoadPausesAsync(rentals);
        return rentals;
    }

    public async Task<Rental?> GetByIdAsync(long id)
    {
        List<Rental> rentals = await _database.QueryAsync(
            SelectRental + " WHERE r.id = @id", Map, new NpgsqlParameter("id", id));
        await LoadPausesAsync(rentals);
        return rentals.FirstOrDefault();
    }

    public async Task<List<Rental>> GetByCustomerAsync(long customerId)
    {
        List<Rental> rentals = await _database.QueryAsync(
            SelectRental + " WHERE r.customer_id = @customerId ORDER BY r.started_at DESC",
            Map,
            new NpgsqlParameter("customerId", customerId));
        await LoadPausesAsync(rentals);
        return rentals;
    }

    /// <summary>Ödenmemiş borç kayıtları. customerId null ise bütün müşteriler.</summary>
    public Task<List<Rental>> GetDebtsAsync(long? customerId)
    {
        const string sql = SelectRental + """

            WHERE r.payment_status = 'Debt' AND (@customerId IS NULL OR r.customer_id = @customerId)
            ORDER BY r.ended_at
            """;
        return _database.QueryAsync(sql, Map, NullableLong("customerId", customerId));
    }

    public async Task<List<Rental>> GetPageAsync(RentalStatus? status, long? computerId, int limit, int offset)
    {
        const string sql = $"""
            {SelectRental}
            {PageFilter}
            ORDER BY r.started_at DESC, r.id DESC
            LIMIT @limit OFFSET @offset
            """;
        List<Rental> rentals = await _database.QueryAsync(
            sql,
            Map,
            NullableText("status", status?.ToString()),
            NullableLong("computerId", computerId),
            new NpgsqlParameter("limit", limit),
            new NpgsqlParameter("offset", offset));
        await LoadPausesAsync(rentals);
        return rentals;
    }

    public async Task<long> CountAsync(RentalStatus? status, long? computerId)
    {
        object? count = await _database.ScalarAsync(
            $"SELECT count(*) FROM rentals r {PageFilter}",
            NullableText("status", status?.ToString()),
            NullableLong("computerId", computerId));
        return (long)count!;
    }

    // ---------------------------------------------------------------- Yazma

    /// <summary>
    /// Kiralamayı tek SQL komutuyla başlatır ve o anki isim/fiyat bilgilerini kopyalar.
    /// Bilgisayar veya müşteri yoksa null döner. Aynı bilgisayara ya da müşteriye ikinci
    /// kiralama açılmasını veritabanındaki benzersiz indeksler engeller.
    /// </summary>
    public async Task<long?> StartAsync(long computerId, long customerId, DateTime startedAt)
    {
        const string sql = """
            INSERT INTO rentals (computer_id, customer_id, salon_id, computer_name, customer_name,
                                 salon_name, salon_port, hourly_rate, status, started_at)
            SELECT c.id, cu.id, s.id, c.name, cu.first_name || ' ' || cu.last_name,
                   s.name, s.port, c.hourly_rate, 'Active', @startedAt
            FROM computers c
            JOIN salons s ON s.id = c.salon_id
            CROSS JOIN customers cu
            WHERE c.id = @computerId AND c.deleted_at IS NULL
              AND cu.id = @customerId AND cu.deleted_at IS NULL
            FOR SHARE OF c, cu
            RETURNING id
            """;
        try
        {
            object? id = await _database.ScalarAsync(
                sql,
                new NpgsqlParameter("computerId", computerId),
                new NpgsqlParameter("customerId", customerId),
                new NpgsqlParameter("startedAt", startedAt));
            return (long?)id;
        }
        catch (PostgresException exception) when (exception.ConstraintName == "ux_rentals_open_computer")
        {
            throw new ConflictException("Bu bilgisayar şu anda kullanımda.");
        }
        catch (PostgresException exception) when (exception.ConstraintName == "ux_rentals_open_customer")
        {
            throw new ConflictException("Bu müşteri başka bir bilgisayarda aktif kiralamaya sahip.");
        }
    }

    /// <summary>Yalnızca süren kiralama duraklatılır. Durum uygun değilse false döner.</summary>
    public async Task<bool> PauseAsync(long id, DateTime pausedAt)
    {
        const string sql = """
            WITH paused AS (
                UPDATE rentals SET status = 'Paused', version = version + 1
                WHERE id = @id AND status = 'Active'
                RETURNING id
            )
            INSERT INTO rental_pauses (rental_id, paused_at)
            SELECT id, @pausedAt FROM paused
            """;
        int inserted = await _database.ExecuteAsync(
            sql, new NpgsqlParameter("id", id), new NpgsqlParameter("pausedAt", pausedAt));
        return inserted > 0;
    }

    public async Task<bool> ResumeAsync(long id, DateTime resumedAt)
    {
        const string sql = """
            WITH resumed AS (
                UPDATE rentals SET status = 'Active', version = version + 1
                WHERE id = @id AND status = 'Paused'
                RETURNING id
            )
            UPDATE rental_pauses SET resumed_at = greatest(paused_at, @resumedAt)
            WHERE resumed_at IS NULL AND rental_id IN (SELECT id FROM resumed)
            """;
        int updated = await _database.ExecuteAsync(
            sql, new NpgsqlParameter("id", id), new NpgsqlParameter("resumedAt", resumedAt));
        return updated > 0;
    }

    /// <summary>
    /// Kiralamayı bitirir (AwaitingPayment veya Cancelled) ve kesin tutarı yazar.
    /// Hesap yapıldıktan sonra kiralama değiştiyse (version farklıysa) hiçbir şey yazmaz.
    /// </summary>
    public async Task<bool> FinishAsync(
        Rental rental, RentalStatus newStatus, DateTime endedAt, long billableSeconds, decimal totalAmount)
    {
        const string sql = """
            WITH finished AS (
                UPDATE rentals
                SET status = @status, ended_at = @endedAt, billable_seconds = @seconds,
                    total_amount = @amount, is_locked = false, version = version + 1
                WHERE id = @id AND version = @version AND status IN ('Active', 'Paused')
                RETURNING id
            ), closed_pause AS (
                UPDATE rental_pauses SET resumed_at = greatest(paused_at, @endedAt)
                WHERE resumed_at IS NULL AND rental_id IN (SELECT id FROM finished)
            )
            SELECT id FROM finished
            """;
        object? id = await _database.ScalarAsync(
            sql,
            new NpgsqlParameter("id", rental.Id),
            new NpgsqlParameter("version", rental.Version),
            new NpgsqlParameter("status", newStatus.ToString()),
            new NpgsqlParameter("endedAt", endedAt),
            new NpgsqlParameter("seconds", billableSeconds),
            new NpgsqlParameter("amount", totalAmount));
        return id != null;
    }

    public async Task<bool> SetLockedAsync(long id, bool isLocked)
    {
        const string sql = """
            UPDATE rentals SET is_locked = @isLocked
            WHERE id = @id AND status IN ('Active', 'Paused')
            """;
        int updated = await _database.ExecuteAsync(
            sql, new NpgsqlParameter("id", id), new NpgsqlParameter("isLocked", isLocked));
        return updated > 0;
    }

    /// <summary>Yeniden başlatma süreyi etkilemez; yalnızca kilidi kaldırıp zamanı kaydeder.</summary>
    public async Task<bool> RestartAsync(long id, DateTime restartedAt)
    {
        const string sql = """
            UPDATE rentals SET is_locked = false, last_restarted_at = @restartedAt
            WHERE id = @id AND status IN ('Active', 'Paused')
            """;
        int updated = await _database.ExecuteAsync(
            sql, new NpgsqlParameter("id", id), new NpgsqlParameter("restartedAt", restartedAt));
        return updated > 0;
    }

    // ----------------------------------------------------------- Yardımcılar

    private async Task LoadPausesAsync(List<Rental> rentals)
    {
        if (rentals.Count == 0)
        {
            return;
        }

        long[] rentalIds = rentals.Select(rental => rental.Id).ToArray();
        const string sql = """
            SELECT rental_id, paused_at, resumed_at FROM rental_pauses
            WHERE rental_id = ANY(@ids) ORDER BY paused_at
            """;
        List<RentalPause> pauses = await _database.QueryAsync(sql, MapPause, new NpgsqlParameter("ids", rentalIds));

        foreach (Rental rental in rentals)
        {
            rental.Pauses = pauses.Where(pause => pause.RentalId == rental.Id).ToList();
        }
    }

    // Null olabilen parametrelerde PostgreSQL tipi tahmin edemez; tip açıkça belirtilir.
    private static NpgsqlParameter NullableLong(string name, long? value)
    {
        return new NpgsqlParameter(name, NpgsqlDbType.Bigint) { Value = (object?)value ?? DBNull.Value };
    }

    private static NpgsqlParameter NullableText(string name, string? value)
    {
        return new NpgsqlParameter(name, NpgsqlDbType.Text) { Value = (object?)value ?? DBNull.Value };
    }

    private static RentalPause MapPause(NpgsqlDataReader reader)
    {
        return new RentalPause
        {
            RentalId = reader.GetLong("rental_id"),
            PausedAt = reader.GetUtc("paused_at"),
            ResumedAt = reader.GetNullableUtc("resumed_at")
        };
    }

    private static Rental Map(NpgsqlDataReader reader)
    {
        return new Rental
        {
            Id = reader.GetLong("id"),
            ComputerId = reader.GetLong("computer_id"),
            CustomerId = reader.GetLong("customer_id"),
            SalonId = reader.GetLong("salon_id"),
            ComputerName = reader.GetText("computer_name"),
            CustomerName = reader.GetText("customer_name"),
            SalonName = reader.GetText("salon_name"),
            SalonPort = reader.GetInt("salon_port"),
            HourlyRate = reader.GetMoney("hourly_rate"),
            Status = reader.GetEnum<RentalStatus>("status"),
            PaymentStatus = reader.GetEnum<PaymentStatus>("payment_status"),
            StartedAt = reader.GetUtc("started_at"),
            EndedAt = reader.GetNullableUtc("ended_at"),
            BillableSeconds = reader.GetNullableLong("billable_seconds"),
            TotalAmount = reader.GetNullableMoney("total_amount"),
            IsLocked = reader.GetBool("is_locked"),
            LastRestartedAt = reader.GetNullableUtc("last_restarted_at"),
            Version = reader.GetInt("version"),
            ComputerArchived = reader.GetBool("computer_archived"),
            CustomerArchived = reader.GetBool("customer_archived"),
            SalonArchived = reader.GetBool("salon_archived")
        };
    }
}
