using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using slt_e_running_chart.Repositories;
using slt_e_running_chart.Services;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
}

const string frontendCorsPolicy = "Frontend";
const string serviceUserScheme = "ServiceUser";

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<ApproveMonthlySummaryRepository>();
builder.Services.AddScoped<ApproveMonthlySummaryService>();

builder.Services
    .AddAuthentication(serviceUserScheme)
    .AddScheme<AuthenticationSchemeOptions, ServiceUserAuthenticationHandler>(serviceUserScheme, _ => { });

builder.Services.AddAuthorization();

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
});

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy(frontendCorsPolicy, policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod();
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

app.Run();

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
            new(ClaimTypes.Name, user.UserId),
            new("GroupId", user.GroupId)
        };

        var role = MapRole(user.GroupId);
        if (!string.IsNullOrWhiteSpace(role))
            claims.Add(new Claim(ClaimTypes.Role, role));

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }

    private static string? MapRole(string groupId) => groupId switch
    {
        "0" or "1" => "Admin",
        "2" or "4" or "5" or "6" or "GM" => "Manager",
        _ => null
    };
}