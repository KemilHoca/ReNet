using InternetCafe.Api.Data;
using InternetCafe.Api.Models;
using Npgsql;

namespace InternetCafe.Api.Repositories;

public class PaymentRepository
{
    private const string SelectPayment = """
        SELECT id, customer_id, customer_name, method, total_amount, is_debt_payment, paid_at
        FROM payments
        """;

    private readonly Database _database;

    public PaymentRepository(Database database)
    {
        _database = database;
    }

    public async Task<List<Payment>> GetPageAsync(int limit, int offset)
    {
        List<Payment> payments = await _database.QueryAsync(
            SelectPayment + " ORDER BY paid_at DESC, id DESC LIMIT @limit OFFSET @offset",
            Map,
            new NpgsqlParameter("limit", limit),
            new NpgsqlParameter("offset", offset));
        await LoadAllocationsAsync(payments);
        return payments;
    }

    public async Task<long> CountAsync()
    {
        object? count = await _database.ScalarAsync("SELECT count(*) FROM payments");
        return (long)count!;
    }

    public async Task<Payment?> GetByIdAsync(long id)
    {
        List<Payment> payments = await _database.QueryAsync(
            SelectPayment + " WHERE id = @id", Map, new NpgsqlParameter("id", id));
        await LoadAllocationsAsync(payments);
        return payments.FirstOrDefault();
    }

    /// <summary>
    /// Biten oturumun tamamını tahsil eder ve ödeme kaydı oluşturur.
    /// Oturum tahsilat beklemiyorsa (örneğin diğer ekrandan ödendiyse) null döner.
    /// </summary>
    public Task<long?> CollectRentalAsync(long rentalId, PaymentMethod method, DateTime paidAt)
    {
        const string settleSql = """
            UPDATE rentals SET status = 'Completed', payment_status = 'Paid'
            WHERE id = @rentalId AND status = 'AwaitingPayment'
            RETURNING id, total_amount, customer_id, customer_name
            """;
        return SettleAsync(settleSql, method, false, paidAt, 1, new NpgsqlParameter("rentalId", rentalId));
    }

    /// <summary>Biten oturumun tamamını borç olarak kaydeder.</summary>
    public async Task<bool> MarkAsDebtAsync(long rentalId)
    {
        const string sql = """
            UPDATE rentals SET status = 'Completed', payment_status = 'Debt'
            WHERE id = @rentalId AND status = 'AwaitingPayment'
            """;
        return await _database.ExecuteAsync(sql, new NpgsqlParameter("rentalId", rentalId)) > 0;
    }

    /// <summary>
    /// Verilen borçları tek ödemeyle tamamen kapatır.
    /// Borçlardan biri bile daha önce kapatılmışsa hiçbir kayıt değişmez ve null döner.
    /// </summary>
    public Task<long?> CollectDebtsAsync(long customerId, long[] rentalIds, PaymentMethod method, DateTime paidAt)
    {
        const string settleSql = """
            UPDATE rentals SET payment_status = 'Paid'
            WHERE customer_id = @customerId AND payment_status = 'Debt' AND id = ANY(@rentalIds)
            RETURNING id, total_amount, customer_id, customer_name
            """;
        return SettleAsync(
            settleSql,
            method,
            true,
            paidAt,
            rentalIds.Length,
            new NpgsqlParameter("customerId", customerId),
            new NpgsqlParameter("rentalIds", rentalIds));
    }

    /// <summary>
    /// Kiralamaları "ödendi" yapar, ödeme ve dağılım satırlarını ekler.
    /// Hepsi tek transaction içindedir: ya tamamı kaydedilir ya da hiçbiri.
    /// </summary>
    private async Task<long?> SettleAsync(
        string settleSql,
        PaymentMethod method,
        bool isDebtPayment,
        DateTime paidAt,
        int expectedRentalCount,
        params NpgsqlParameter[] settleParameters)
    {
        await using NpgsqlConnection connection = await _database.OpenConnectionAsync();
        await using NpgsqlTransaction transaction = await connection.BeginTransactionAsync();

        List<SettledRental> settledRentals = new List<SettledRental>();
        await using (NpgsqlCommand settleCommand = new NpgsqlCommand(settleSql, connection, transaction))
        {
            settleCommand.Parameters.AddRange(settleParameters);
            await using NpgsqlDataReader reader = await settleCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                settledRentals.Add(MapSettledRental(reader));
            }
        }

        if (settledRentals.Count != expectedRentalCount)
        {
            await transaction.RollbackAsync();
            return null;
        }

        const string paymentSql = """
            INSERT INTO payments (customer_id, customer_name, method, total_amount, is_debt_payment, paid_at)
            VALUES (@customerId, @customerName, @method, @totalAmount, @isDebtPayment, @paidAt)
            RETURNING id
            """;
        await using NpgsqlCommand paymentCommand = new NpgsqlCommand(paymentSql, connection, transaction);
        paymentCommand.Parameters.AddWithValue("customerId", settledRentals[0].CustomerId);
        paymentCommand.Parameters.AddWithValue("customerName", settledRentals[0].CustomerName);
        paymentCommand.Parameters.AddWithValue("method", method.ToString());
        paymentCommand.Parameters.AddWithValue("totalAmount", settledRentals.Sum(rental => rental.Amount));
        paymentCommand.Parameters.AddWithValue("isDebtPayment", isDebtPayment);
        paymentCommand.Parameters.AddWithValue("paidAt", paidAt);
        object? paymentId = await paymentCommand.ExecuteScalarAsync();

        const string allocationSql = """
            INSERT INTO payment_allocations (payment_id, rental_id, amount)
            VALUES (@paymentId, @rentalId, @amount)
            """;
        foreach (SettledRental rental in settledRentals)
        {
            await using NpgsqlCommand allocationCommand = new NpgsqlCommand(allocationSql, connection, transaction);
            allocationCommand.Parameters.AddWithValue("paymentId", paymentId!);
            allocationCommand.Parameters.AddWithValue("rentalId", rental.RentalId);
            allocationCommand.Parameters.AddWithValue("amount", rental.Amount);
            await allocationCommand.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
        return (long)paymentId!;
    }

    private async Task LoadAllocationsAsync(List<Payment> payments)
    {
        long[] paymentIds = payments.Select(payment => payment.Id).ToArray();
        const string sql = """
            SELECT a.payment_id, a.rental_id, a.amount, r.computer_name, r.salon_name, r.started_at
            FROM payment_allocations a
            JOIN rentals r ON r.id = a.rental_id
            WHERE a.payment_id = ANY(@ids)
            ORDER BY a.id
            """;
        List<PaymentAllocation> allocations = await _database.QueryAsync(
            sql, MapAllocation, new NpgsqlParameter("ids", paymentIds));

        foreach (Payment payment in payments)
        {
            payment.Allocations = allocations.Where(item => item.PaymentId == payment.Id).ToList();
        }
    }

    private static Payment Map(NpgsqlDataReader reader)
    {
        return new Payment
        {
            Id = reader.GetLong("id"),
            CustomerId = reader.GetLong("customer_id"),
            CustomerName = reader.GetText("customer_name"),
            Method = reader.GetEnum<PaymentMethod>("method"),
            TotalAmount = reader.GetMoney("total_amount"),
            IsDebtPayment = reader.GetBool("is_debt_payment"),
            PaidAt = reader.GetUtc("paid_at")
        };
    }

    private static PaymentAllocation MapAllocation(NpgsqlDataReader reader)
    {
        return new PaymentAllocation
        {
            PaymentId = reader.GetLong("payment_id"),
            RentalId = reader.GetLong("rental_id"),
            Amount = reader.GetMoney("amount"),
            ComputerName = reader.GetText("computer_name"),
            SalonName = reader.GetText("salon_name"),
            StartedAt = reader.GetUtc("started_at")
        };
    }

    private static SettledRental MapSettledRental(NpgsqlDataReader reader)
    {
        return new SettledRental
        {
            RentalId = reader.GetLong("id"),
            Amount = reader.GetMoney("total_amount"),
            CustomerId = reader.GetLong("customer_id"),
            CustomerName = reader.GetText("customer_name")
        };
    }

    /// <summary>Tahsilat sırasında kapatılan kiralamanın ödeme için gereken bilgileri.</summary>
    private class SettledRental
    {
        public long RentalId { get; set; }
        public decimal Amount { get; set; }
        public long CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
    }
}
