using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.Models;

namespace slt_e_running_chart.Middleware;

/// <summary>
/// Translates domain, validation, and database exceptions into consistent RFC 7807 ProblemDetails responses.
/// </summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            ApiException apiEx => (apiEx.StatusCode, apiEx.Title, apiEx.Message),
            OracleException oracleEx => MapOracleException(oracleEx),
            InvalidOperationException invEx => (StatusCodes.Status500InternalServerError, "Configuration or State Error", invEx.Message),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error", "An unexpected error occurred while processing the request.")
        };

        if (statusCode >= 500)
        {
            logger.LogError(exception, "Unhandled error processing {Method} {Path}",
                httpContext.Request.Method, httpContext.Request.Path);
        }

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }

    private static (int StatusCode, string Title, string Detail) MapOracleException(OracleException ex)
    {
        return ex.Number switch
        {
            12514 or 12541 or 12154 => (StatusCodes.Status503ServiceUnavailable, "Database Unavailable",
                "Could not connect to the Oracle database service. Verify your connection string and database status."),
            1017 => (StatusCodes.Status503ServiceUnavailable, "Database Authentication Failed",
                "Invalid Oracle database credentials."),
            _ => (StatusCodes.Status500InternalServerError, "Database Error",
                $"Database operation failed (ORA-{ex.Number:D5}).")
        };
    }
}
