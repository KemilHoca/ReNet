using InternetCafe.Api.Data;
using InternetCafe.Api.Models;
using Npgsql;

namespace InternetCafe.Api.Repositories;

public class CustomerRepository
{
    private const string SelectCustomer = """
        SELECT c.id, c.first_name, c.last_name, c.phone, c.created_at,
               coalesce(r.total_debt, 0) AS total_debt,
               coalesce(r.rental_count, 0)::int AS rental_count,
               coalesce(r.has_open_rental, false) AS has_open_rental
        FROM customers c
        LEFT JOIN (
            SELECT customer_id,
                   count(*) AS rental_count,
                   sum(total_amount) FILTER (WHERE payment_status = 'Debt') AS total_debt,
                   bool_or(status IN ('Active', 'Paused', 'AwaitingPayment')) AS has_open_rental
            FROM rentals
            GROUP BY customer_id
        ) r ON r.customer_id = c.id
        WHERE c.deleted_at IS NULL
        """;

    private readonly Database _database;

    public CustomerRepository(Database database)
    {
        _database = database;
    }

    /// <summary>İsim veya telefon içinde arama yapar. Boş arama bütün müşterileri getirir.</summary>
    public Task<List<Customer>> SearchAsync(string search)
    {
        const string sql = SelectCustomer + """

             AND (
                @search = ''
                OR strpos(normalize_text(c.first_name || ' ' || c.last_name), normalize_text(@search)) > 0
                OR (normalize_phone(@search) <> ''
                    AND strpos(normalize_phone(c.phone), normalize_phone(@search)) > 0)
             )
             ORDER BY normalize_text(c.first_name), normalize_text(c.last_name), c.id
            """;
        return _database.QueryAsync(sql, Map, new NpgsqlParameter("search", search));
    }

    public Task<Customer?> GetByIdAsync(long id)
    {
        return _database.QuerySingleAsync(SelectCustomer + " AND c.id = @id", Map, new NpgsqlParameter("id", id));
    }

    /// <summary>Aynı ad, soyad ve telefona sahip aktif müşterileri bulur.</summary>
    public Task<List<Customer>> FindDuplicatesAsync(string firstName, string lastName, string? phone)
    {
        const string sql = SelectCustomer + """

             AND normalize_text(c.first_name) = normalize_text(@firstName)
             AND normalize_text(c.last_name) = normalize_text(@lastName)
             AND normalize_phone(c.phone) = normalize_phone(@phone)
             ORDER BY c.id
            """;
        return _database.QueryAsync(
            sql,
            Map,
            new NpgsqlParameter("firstName", firstName),
            new NpgsqlParameter("lastName", lastName),
            new NpgsqlParameter("phone", phone ?? ""));
    }

    public async Task<long> CreateAsync(string firstName, string lastName, string? phone)
    {
        const string sql = """
            INSERT INTO customers (first_name, last_name, phone)
            VALUES (@firstName, @lastName, @phone)
            RETURNING id
            """;
        object? id = await _database.ScalarAsync(
            sql,
            new NpgsqlParameter("firstName", firstName),
            new NpgsqlParameter("lastName", lastName),
            new NpgsqlParameter("phone", (object?)phone ?? DBNull.Value));
        return (long)id!;
    }

    public async Task<bool> UpdateAsync(long id, string firstName, string lastName, string? phone)
    {
        const string sql = """
            UPDATE customers SET first_name = @firstName, last_name = @lastName, phone = @phone
            WHERE id = @id AND deleted_at IS NULL
            """;
        int updated = await _database.ExecuteAsync(
            sql,
            new NpgsqlParameter("id", id),
            new NpgsqlParameter("firstName", firstName),
            new NpgsqlParameter("lastName", lastName),
            new NpgsqlParameter("phone", (object?)phone ?? DBNull.Value));
        return updated > 0;
    }

    /// <summary>
    /// Kiralama geçmişi yoksa müşteriyi tamamen siler, varsa arşivler.
    /// Açık kiralaması veya borcu olan müşteriye dokunmaz ve false döner.
    /// </summary>
    public async Task<bool> DeleteOrArchiveAsync(long id)
    {
        await using NpgsqlConnection connection = await _database.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        // Satır kilidi, silme sırasında bu müşteriyle yeni kiralama başlatılmasını önler.
        await using NpgsqlCommand lockCommand = new NpgsqlCommand(
            "SELECT id FROM customers WHERE id = @id FOR UPDATE", connection, transaction);
        lockCommand.Parameters.AddWithValue("id", id);
        await lockCommand.ExecuteScalarAsync();

        const string deleteSql = """
            DELETE FROM customers
            WHERE id = @id AND NOT EXISTS (SELECT 1 FROM rentals WHERE customer_id = @id)
            """;
        await using NpgsqlCommand deleteCommand = new NpgsqlCommand(deleteSql, connection, transaction);
        deleteCommand.Parameters.AddWithValue("id", id);
        int changed = await deleteCommand.ExecuteNonQueryAsync();

        if (changed == 0)
        {
            const string archiveSql = """
                UPDATE customers SET deleted_at = now()
                WHERE id = @id AND deleted_at IS NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM rentals
                      WHERE customer_id = @id
                        AND (status IN ('Active', 'Paused', 'AwaitingPayment') OR payment_status = 'Debt'))
                """;
            await using NpgsqlCommand archiveCommand = new NpgsqlCommand(archiveSql, connection, transaction);
            archiveCommand.Parameters.AddWithValue("id", id);
            changed = await archiveCommand.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
        return changed > 0;
    }

    private static Customer Map(NpgsqlDataReader reader)
    {
        return new Customer
        {
            Id = reader.GetLong("id"),
            FirstName = reader.GetText("first_name"),
            LastName = reader.GetText("last_name"),
            Phone = reader.GetNullableText("phone"),
            CreatedAt = reader.GetUtc("created_at"),
            TotalDebt = reader.GetMoney("total_debt"),
            RentalCount = reader.GetInt("rental_count"),
            HasOpenRental = reader.GetBool("has_open_rental")
        };
    }
}
