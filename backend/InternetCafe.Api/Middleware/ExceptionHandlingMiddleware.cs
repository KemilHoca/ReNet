using InternetCafe.Api.Data;
using InternetCafe.Api.DTOs;
using InternetCafe.Api.Exceptions;
using Npgsql;

namespace InternetCafe.Api.Middleware;

/// <summary>
/// Hataların HTTP durum koduna çevrildiği tek yer. Beklenmeyen hataların ayrıntısı
/// yalnızca terminale yazılır; kullanıcıya stack trace gönderilmez.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (InvalidInputException exception)
        {
            await WriteErrorAsync(context, StatusCodes.Status400BadRequest, exception.Message);
        }
        catch (NotFoundException exception)
        {
            await WriteErrorAsync(context, StatusCodes.Status404NotFound, exception.Message);
        }
        catch (ConflictException exception)
        {
            await WriteErrorAsync(context, StatusCodes.Status409Conflict, exception.Message);
        }
        catch (DatabaseNotConfiguredException exception)
        {
            await WriteErrorAsync(context, StatusCodes.Status503ServiceUnavailable, exception.Message);
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UndefinedTable)
        {
            _logger.LogError(exception, "Veritabanı şeması eksik.");
            await WriteErrorAsync(
                context,
                StatusCodes.Status503ServiceUnavailable,
                "Veritabanı tabloları bulunamadı. Önce 01_schema.sql ve 02_seed.sql dosyalarını çalıştırın.");
        }
        catch (NpgsqlException exception) when (exception is not PostgresException)
        {
            _logger.LogError(exception, "Veritabanına ulaşılamadı.");
            await WriteErrorAsync(
                context, StatusCodes.Status503ServiceUnavailable, "Veritabanına şu anda ulaşılamıyor.");
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Beklenmeyen hata: {Method} {Path}", context.Request.Method, context.Request.Path);
            await WriteErrorAsync(
                context, StatusCodes.Status500InternalServerError, "Beklenmeyen bir hata oluştu.");
        }
    }

    private static Task WriteErrorAsync(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(new ErrorResponse { Message = message });
    }
}
