using InternetCafe.Api.Data;
using InternetCafe.Api.Models;
using Npgsql;

namespace InternetCafe.Api.Repositories;

public class AdminUserRepository
{
    private readonly Database _database;

    public AdminUserRepository(Database database)
    {
        _database = database;
    }

    public Task<AdminUser?> GetByUsernameAsync(string username)
    {
        const string sql = """
            SELECT id, username, password_hash, must_change_password
            FROM admin_users
            WHERE username = @username
            """;
        return _database.QuerySingleAsync(sql, Map, new NpgsqlParameter("username", username));
    }

    /// <summary>Sistemde hiç yönetici yoksa ilk hesabı ekler. Eklendiyse true döner.</summary>
    public async Task<bool> CreateFirstAdminAsync(string username, string passwordHash)
    {
        const string sql = """
            INSERT INTO admin_users (username, password_hash, must_change_password)
            SELECT @username, @passwordHash, true
            WHERE NOT EXISTS (SELECT 1 FROM admin_users)
            ON CONFLICT (username) DO NOTHING
            """;
        int inserted = await _database.ExecuteAsync(
            sql,
            new NpgsqlParameter("username", username),
            new NpgsqlParameter("passwordHash", passwordHash));
        return inserted > 0;
    }

    public Task UpdatePasswordAsync(long id, string passwordHash)
    {
        const string sql = """
            UPDATE admin_users
            SET password_hash = @passwordHash, must_change_password = false, updated_at = now()
            WHERE id = @id
            """;
        return _database.ExecuteAsync(
            sql,
            new NpgsqlParameter("id", id),
            new NpgsqlParameter("passwordHash", passwordHash));
    }

    private static AdminUser Map(NpgsqlDataReader reader)
    {
        return new AdminUser
        {
            Id = reader.GetLong("id"),
            Username = reader.GetText("username"),
            PasswordHash = reader.GetText("password_hash"),
            MustChangePassword = reader.GetBool("must_change_password")
        };
    }
}
