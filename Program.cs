using System.Security.Claims;
using System.Text.Encodings.Web;
using ERunningChart.Api.Authorization;
using ERunningChart.Api.Extensions;
using ERunningChart.Api.Models;
using ERunningChart.Api.Repositories;
using ERunningChart.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using slt_e_running_chart.Data;
using slt_e_running_chart.Middleware;
using slt_e_running_chart.Repositories;
using slt_e_running_chart.Services;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration
        .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
        .AddEnvironmentVariables()
        .AddCommandLine(args);
}

const string frontendCorsPolicy = "Frontend";
const string serviceUserScheme = "ServiceUser";

builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi();
builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");

// Infrastructure & Data
builder.Services.AddScoped<OracleConnectionFactory>();
builder.Services.AddScoped<IPasswordHasher<LoginUser>, PasswordHasher<LoginUser>>();

// Repositories
builder.Services.AddScoped<AuthUserRepository>();
builder.Services.AddScoped<LoginUserRepository>();
builder.Services.AddScoped<ManualTripInfoRepository>();
builder.Services.AddScoped<MonthlySummaryRepository>();
builder.Services.AddScoped<MonthlySummaryRemovalRepository>();
builder.Services.AddScoped<ApproveMonthlySummaryRepository>();
builder.Services.AddScoped<VehicleRepository>();
builder.Services.AddScoped<DailyTripRepository>();
builder.Services.AddScoped<ReportRepository>();

// Services
builder.Services.AddScoped<HealthService>();
builder.Services.AddScoped<UserContextService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<MonthlySummaryService>();
builder.Services.AddScoped<ApproveMonthlySummaryService>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<DailyTripService>();
builder.Services.AddScoped<ReportService>();

// Authentication & Authorization
builder.Services.AddCookieSessionAuthentication();
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, ServiceUserAuthenticationHandler>(serviceUserScheme, _ => { });

builder.Services.AddRoleAuthorization();
builder.Services.AddAuthorization();

// Error Handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(frontendCorsPolicy, policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
    });
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors(frontendCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

public sealed class ServiceUserAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    ApproveMonthlySummaryService summaryService)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var user = await summaryService.GetCurrentUserAsync(Context, Context.RequestAborted);
        if (user is null)
            return AuthenticateResult.Fail("Missing or inactive user.");

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId),
            new(ClaimTypes.Name, user.UserId),
            new(ClaimTypes.Role, user.RoleName)
        };

        if (user.RoleId.HasValue)
            claims.Add(new Claim("RoleId", user.RoleId.Value.ToString()));

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }
}