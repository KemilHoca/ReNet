using Npgsql;

namespace InternetCafe.Api.Data;

/// <summary>Sütunları adıyla okumayı kolaylaştıran kısa yardımcılar.</summary>
public static class DataReaderExtensions
{
    public static long GetLong(this NpgsqlDataReader reader, string column)
    {
        return reader.GetInt64(reader.GetOrdinal(column));
    }

    public static int GetInt(this NpgsqlDataReader reader, string column)
    {
        return reader.GetInt32(reader.GetOrdinal(column));
    }

    public static string GetText(this NpgsqlDataReader reader, string column)
    {
        return reader.GetString(reader.GetOrdinal(column));
    }

    public static bool GetBool(this NpgsqlDataReader reader, string column)
    {
        return reader.GetBoolean(reader.GetOrdinal(column));
    }

    public static decimal GetMoney(this NpgsqlDataReader reader, string column)
    {
        return reader.GetDecimal(reader.GetOrdinal(column));
    }

    /// <summary>timestamptz değerini UTC DateTime olarak okur.</summary>
    public static DateTime GetUtc(this NpgsqlDataReader reader, string column)
    {
        return reader.GetDateTime(reader.GetOrdinal(column));
    }

    public static string? GetNullableText(this NpgsqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    public static long? GetNullableLong(this NpgsqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt64(ordinal);
    }

    public static decimal? GetNullableMoney(this NpgsqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetDecimal(ordinal);
    }

    public static DateTime? GetNullableUtc(this NpgsqlDataReader reader, string column)
    {
        int ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetDateTime(ordinal);
    }

    public static T GetEnum<T>(this NpgsqlDataReader reader, string column) where T : struct, Enum
    {
        return Enum.Parse<T>(reader.GetText(column));
    }
}
