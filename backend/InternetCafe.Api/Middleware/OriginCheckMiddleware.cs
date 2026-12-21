using InternetCafe.Api.DTOs;
using InternetCafe.Api.Services;

namespace InternetCafe.Api.Middleware;

/// <summary>
/// Tarayıcı, "localhost" çerezini bütün localhost portlarına gönderir. CORS yanıtın okunmasını
/// engeller ama isteğin çalışmasını engellemez. Bu nedenle veri değiştiren istekler, yalnızca
/// tanınan sayfalardan (yönetim paneli, Swagger, salon portları) geliyorsa kabul edilir.
/// </summary>
public class OriginCheckMiddleware
{
    private readonly RequestDelegate _next;
    private readonly AllowedOriginService _allowedOriginService;

    public OriginCheckMiddleware(RequestDelegate next, AllowedOriginService allowedOriginService)
    {
        _next = next;
        _allowedOriginService = allowedOriginService;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        string method = context.Request.Method;
        bool isReadOnly = HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method);
        string origin = context.Request.Headers.Origin.ToString();

        // Origin başlığını tarayıcı ekler; curl gibi araçlarda bulunmaz.
        if (!isReadOnly && origin != "" && !_allowedOriginService.IsAllowed(origin))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new ErrorResponse { Message = "Bu adresten işlem yapılamaz." });
            return;
        }

        await _next(context);
    }
}
