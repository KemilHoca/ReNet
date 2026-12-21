using System.Text.Json.Serialization;
using InternetCafe.Api.Controllers;
using InternetCafe.Api.Data;
using InternetCafe.Api.DTOs;
using InternetCafe.Api.Middleware;
using InternetCafe.Api.Repositories;
using InternetCafe.Api.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------- Controller ve doğrulama
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Enum değerleri sayı yerine "Active", "Cash" gibi okunabilir metinlerle taşınır.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(null, allowIntegerValues: false));
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        // Doğrulama hataları da diğer hatalarla aynı biçimde döner: { "message": "..." }
        options.InvalidModelStateResponseFactory = context =>
        {
            IEnumerable<string> messages = context.ModelState.Values
                .SelectMany(entry => entry.Errors)
                .Select(error => error.ErrorMessage);
            return new BadRequestObjectResult(new ErrorResponse { Message = string.Join(" ", messages.Distinct()) });
        };
    });

// ---------------------------------------------------------------- Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    string xmlFile = Path.Combine(AppContext.BaseDirectory, "InternetCafe.Api.xml");
    options.IncludeXmlComments(xmlFile);
});

// ---------------------------------------------------------------- Uygulama sınıfları
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<Database>();
builder.Services.AddSingleton<DatabaseInitializer>();
builder.Services.AddSingleton<SalonPortHostManager>();
builder.Services.AddSingleton<AllowedOriginService>();
builder.Services.AddHostedService<SalonPortHostingService>();

builder.Services.AddScoped<AdminUserRepository>();
builder.Services.AddScoped<SettingsRepository>();
builder.Services.AddScoped<SalonRepository>();
builder.Services.AddScoped<ComputerRepository>();
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<RentalRepository>();
builder.Services.AddScoped<PaymentRepository>();
builder.Services.AddScoped<ReportRepository>();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<SettingsService>();
builder.Services.AddScoped<SalonService>();
builder.Services.AddScoped<ComputerService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<RentalService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<DashboardService>();

// ---------------------------------------------------------------- Giriş (HttpOnly çerez)
// Çerezler porta değil host adına bağlıdır. "localhost" çerezi bu yüzden hem yönetim
// panelinde (5173) hem salon portlarında (5201...) geçerlidir.
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "InternetCafe.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
        options.SlidingExpiration = true;

        // API, giriş sayfasına yönlendirmek yerine durum kodu döndürür.
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return context.Response.WriteAsJsonAsync(new ErrorResponse { Message = "Giriş yapmalısınız." });
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return context.Response.WriteAsJsonAsync(
                new ErrorResponse { Message = "Devam etmek için önce ilk şifrenizi değiştirin." });
        };
    });

AuthorizationPolicy signedInPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .Build();

// Aksi belirtilmeyen bütün endpoint'ler: giriş yapılmış ve ilk şifre değiştirilmiş olmalı.
AuthorizationPolicy passwordChangedPolicy = new AuthorizationPolicyBuilder()
    .RequireAuthenticatedUser()
    .RequireAssertion(context => !context.User.HasClaim(AuthPolicies.MustChangePasswordClaim, "true"))
    .Build();

builder.Services.AddAuthorizationBuilder()
    .AddPolicy(AuthPolicies.SignedIn, signedInPolicy)
    .SetFallbackPolicy(passwordChangedPolicy);

builder.Services.AddCors();

WebApplication app = builder.Build();

// "dotnet run -- --init-db": tabloları ve örnek verileri oluşturup çıkar.
if (args.Contains("--init-db"))
{
    await app.Services.GetRequiredService<DatabaseInitializer>().RunAsync();
    return;
}

// ---------------------------------------------------------------- İstek hattı (sıra önemlidir)
AllowedOriginService allowedOrigins = app.Services.GetRequiredService<AllowedOriginService>();
app.UseCors(policy => policy
    .SetIsOriginAllowed(allowedOrigins.IsAllowed)
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials());

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<OriginCheckMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
