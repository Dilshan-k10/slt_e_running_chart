using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using System.Globalization;
using ERunningChart.Api.Authorization;
using ERunningChart.Api.Repositories;

namespace ERunningChart.Api.Extensions;

public static class CookieAuthenticationExtensions
{
    public const string CookieName = "ERunningChart.Auth";

    public static IServiceCollection AddCookieSessionAuthentication(this IServiceCollection services)
    {
        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultSignOutScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.Cookie.Name = CookieName;
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.Cookie.IsEssential = true;
                options.ExpireTimeSpan = TimeSpan.FromDays(1);
                options.SlidingExpiration = false;
                options.Events = new CookieAuthenticationEvents
                {
                    OnValidatePrincipal = async context =>
                    {
                        var name = context.Principal?.Identity?.Name;
                        var id = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                        var cookieRole = context.Principal?.FindFirstValue(ClaimTypes.Role);
                        var repository = context.HttpContext.RequestServices.GetRequiredService<AuthUserRepository>();
                        var user = string.IsNullOrWhiteSpace(name) ? null
                            : await repository.GetByUsernameAsync(name, context.HttpContext.RequestAborted);
                        if (user is null || !user.IsActive ||
                            user.UserId.ToString(CultureInfo.InvariantCulture) != id ||
                            RoleNames.FromDatabase(user.RoleName) != cookieRole || cookieRole is null)
                        {
                            context.RejectPrincipal();
                            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                        }
                    },
                    OnSigningIn = context =>
                    {
                        context.Properties.IsPersistent = false;
                        context.Properties.ExpiresUtc = null;
                        return Task.CompletedTask;
                    },
                    OnRedirectToLogin = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsJsonAsync(new
                        {
                            status = StatusCodes.Status401Unauthorized,
                            error = "Unauthorized",
                            message = "Authentication is required. Please log in first."
                        });
                    },
                    OnRedirectToAccessDenied = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsJsonAsync(new
                        {
                            status = StatusCodes.Status403Forbidden,
                            error = "Forbidden",
                            message = "Access denied. You do not have permission for this role."
                        });
                    }
                };
            });

        return services;
    }
}
