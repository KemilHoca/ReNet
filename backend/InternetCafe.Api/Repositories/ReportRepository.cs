using InternetCafe.Api.Data;
using InternetCafe.Api.DTOs;
using Npgsql;

namespace InternetCafe.Api.Repositories;

/// <summary>
/// Rapor sorguları. Toplam hesap biten kiralamalardan, tahsilat ise ödemelerden okunur;
/// böylece borç yazılan tutarlar tahsil edilmiş gibi görünmez.
/// Tarih aralığı UTC'dir: startUtc dahil, endUtc hariç.
/// </summary>
public class ReportRepository
{
    private readonly Database _database;

    public ReportRepository(Database database)
    {
        _database = database;
    }

    public async Task<ReportSummaryDto> GetSummaryAsync(DateTime startUtc, DateTime endUtc)
    {
        const string sql = """
            SELECT r.total_billed, r.pending_debt, r.rental_count, r.total_seconds, p.cash, p.card
            FROM (
                SELECT coalesce(sum(total_amount), 0) AS total_billed,
                       coalesce(sum(total_amount) FILTER (WHERE payment_status = 'Debt'), 0) AS pending_debt,
                       count(*) AS rental_count,
                       coalesce(sum(billable_seconds), 0)::bigint AS total_seconds
                FROM rentals
                WHERE status = 'Completed' AND ended_at >= @start AND ended_at < @end
            ) r
            CROSS JOIN (
                SELECT coalesce(sum(total_amount) FILTER (WHERE method = 'Cash'), 0) AS cash,
                       coalesce(sum(total_amount) FILTER (WHERE method = 'Card'), 0) AS card
                FROM payments
                WHERE paid_at >= @start AND paid_at < @end
            ) p
            """;
        ReportSummaryDto? summary = await _database.QuerySingleAsync(sql, MapSummary, CreateRange(startUtc, endUtc));
        return summary!;
    }

    /// <summary>Bütün zamanlardaki ödenmemiş borç toplamı.</summary>
    public async Task<decimal> GetTotalOutstandingDebtAsync()
    {
        object? total = await _database.ScalarAsync(
            "SELECT coalesce(sum(total_amount), 0) FROM rentals WHERE payment_status = 'Debt'");
        return (decimal)total!;
    }

    /// <summary>
    /// unit: "day", "week" veya "month". Dönemler Türkiye saatine göre ayrılır.
    /// Hareket olmayan dönemler de sıfır değerle döner; böylece grafikte boşluk atlanmaz.
    /// </summary>
    public Task<List<RevenuePointDto>> GetRevenueAsync(DateTime startUtc, DateTime endUtc, string unit)
    {
        const string sql = """
            WITH movements AS (
                SELECT date_trunc(@unit, ended_at AT TIME ZONE 'Europe/Istanbul') AS period,
                       total_amount AS billed, 0::numeric AS cash, 0::numeric AS card
                FROM rentals
                WHERE status = 'Completed' AND ended_at >= @start AND ended_at < @end
                UNION ALL
                SELECT date_trunc(@unit, paid_at AT TIME ZONE 'Europe/Istanbul'),
                       0,
                       CASE WHEN method = 'Cash' THEN total_amount ELSE 0 END,
                       CASE WHEN method = 'Card' THEN total_amount ELSE 0 END
                FROM payments
                WHERE paid_at >= @start AND paid_at < @end
            ), periods AS (
                SELECT generate_series(
                    date_trunc(@unit, @start AT TIME ZONE 'Europe/Istanbul'),
                    (@end AT TIME ZONE 'Europe/Istanbul') - interval '1 second',
                    ('1 ' || @unit)::interval) AS period
            )
            SELECT p.period::date AS period,
                   coalesce(sum(m.billed), 0) AS billed,
                   coalesce(sum(m.cash), 0) AS cash,
                   coalesce(sum(m.card), 0) AS card
            FROM periods p
            LEFT JOIN movements m ON m.period = p.period
            GROUP BY p.period
            ORDER BY p.period
            """;
        return _database.QueryAsync(
            sql,
            MapRevenue,
            new NpgsqlParameter("start", startUtc),
            new NpgsqlParameter("end", endUtc),
            new NpgsqlParameter("unit", unit));
    }

    public Task<List<ComputerUsageDto>> GetComputerUsageAsync(DateTime startUtc, DateTime endUtc)
    {
        const string sql = """
            SELECT c.id, c.name, s.name AS salon_name, c.deleted_at IS NOT NULL AS is_archived,
                   count(r.id) AS rental_count,
                   coalesce(sum(r.billable_seconds), 0)::bigint AS total_seconds,
                   coalesce(sum(r.total_amount), 0) AS total_billed
            FROM computers c
            JOIN salons s ON s.id = c.salon_id
            LEFT JOIN rentals r ON r.computer_id = c.id AND r.status = 'Completed'
                 AND r.ended_at >= @start AND r.ended_at < @end
            GROUP BY c.id, s.name
            HAVING c.deleted_at IS NULL OR count(r.id) > 0
            ORDER BY total_seconds DESC, c.name
            """;
        return _database.QueryAsync(sql, MapUsage, CreateRange(startUtc, endUtc));
    }

    private static NpgsqlParameter[] CreateRange(DateTime startUtc, DateTime endUtc)
    {
        return new[] { new NpgsqlParameter("start", startUtc), new NpgsqlParameter("end", endUtc) };
    }

    private static ReportSummaryDto MapSummary(NpgsqlDataReader reader)
    {
        decimal cash = reader.GetMoney("cash");
        decimal card = reader.GetMoney("card");
        return new ReportSummaryDto
        {
            TotalBilled = reader.GetMoney("total_billed"),
            PendingDebt = reader.GetMoney("pending_debt"),
            RentalCount = reader.GetLong("rental_count"),
            TotalSeconds = reader.GetLong("total_seconds"),
            CashCollected = cash,
            CardCollected = card,
            TotalCollected = cash + card
        };
    }

    private static RevenuePointDto MapRevenue(NpgsqlDataReader reader)
    {
        decimal cash = reader.GetMoney("cash");
        decimal card = reader.GetMoney("card");
        return new RevenuePointDto
        {
            Period = reader.GetFieldValue<DateOnly>(reader.GetOrdinal("period")),
            TotalBilled = reader.GetMoney("billed"),
            CashCollected = cash,
            CardCollected = card,
            TotalCollected = cash + card
        };
    }

    private static ComputerUsageDto MapUsage(NpgsqlDataReader reader)
    {
        return new ComputerUsageDto
        {
            ComputerId = reader.GetLong("id"),
            ComputerName = reader.GetText("name"),
            SalonName = reader.GetText("salon_name"),
            IsArchived = reader.GetBool("is_archived"),
            RentalCount = reader.GetLong("rental_count"),
            TotalSeconds = reader.GetLong("total_seconds"),
            TotalBilled = reader.GetMoney("total_billed")
        };
    }
}
