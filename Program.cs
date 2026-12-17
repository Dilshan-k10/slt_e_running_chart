using slt_e_running_chart.Data;
using slt_e_running_chart.Middleware;
using slt_e_running_chart.Repositories;
using slt_e_running_chart.Services;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
        .AddEnvironmentVariables()
        .AddCommandLine(args);
}

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddScoped<OracleConnectionFactory>();
builder.Services.AddScoped<MonthlySummaryRepository>();
builder.Services.AddScoped<MonthlySummaryService>();
builder.Services.AddScoped<UserContextService>();
builder.Services.AddScoped<VehicleRepository>();
builder.Services.AddScoped<DailyTripRepository>();
builder.Services.AddScoped<ReportRepository>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<DailyTripService>();
builder.Services.AddScoped<ReportService>();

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

app.MapControllers();
app.Run();
