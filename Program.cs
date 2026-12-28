using ERunningChart.Api.Authorization;
using ERunningChart.Api.Extensions;
using ERunningChart.Api.Models;
using ERunningChart.Api.Repositories;
using ERunningChart.Api.Services;
using Microsoft.AspNetCore.Identity;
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

builder.Services.AddControllersWithViews();
builder.Services.AddOpenApi();
builder.Services.AddScoped<HealthService>();
builder.Services.AddScoped<AuthUserRepository>();
builder.Services.AddScoped<ManualTripInfoRepository>();
builder.Services.AddScoped<OracleConnectionFactory>();
builder.Services.AddScoped<MonthlySummaryRepository>();
builder.Services.AddScoped<MonthlySummaryRemovalRepository>();
builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");
builder.Services.AddScoped<LoginUserRepository>();
builder.Services.AddScoped<MonthlySummaryService>();
builder.Services.AddScoped<UserContextService>();
builder.Services.AddScoped<VehicleRepository>();
builder.Services.AddScoped<DailyTripRepository>();
builder.Services.AddScoped<ReportRepository>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<DailyTripService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<VehicleRepository>();
builder.Services.AddScoped<DailyTripRepository>();
builder.Services.AddScoped<UserContextService>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<DailyTripService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPasswordHasher<LoginUser>, PasswordHasher<LoginUser>>();
builder.Services.AddCookieSessionAuthentication();
builder.Services.AddRoleAuthorization();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
});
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
    var forecast =  Enumerable.Range(1, 5).Select(index =>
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
