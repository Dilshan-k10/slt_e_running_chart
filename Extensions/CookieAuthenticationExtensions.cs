using Microsoft.AspNetCore.Authentication.Cookies;

namespace slt_e_running_chart.Extensions;

/// <summary>
/// Configures ASP.NET Core cookie-based session authentication without JWT or refresh tokens.
/// </summary>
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

                // Keep the server-side authentication ticket valid across requests during an active
                // session without any short-term idle timeout.
                options.ExpireTimeSpan = TimeSpan.FromDays(1);
                options.SlidingExpiration = false;

                options.Events = new CookieAuthenticationEvents
                {
                    OnSigningIn = context =>
                    {
                        // Issue a non-persistent session cookie (no Expires / Max-Age on the HTTP cookie)
                        // so closing and reopening the browser or Postman ends the login session.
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
