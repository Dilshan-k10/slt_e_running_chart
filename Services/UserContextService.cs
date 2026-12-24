using Oracle.ManagedDataAccess.Client;
using slt_e_running_chart.Data;
using slt_e_running_chart.Models;

namespace slt_e_running_chart.Services;

/// <summary>
/// Resolves the active user ID and privilege level for Daily Trips and Vehicle endpoints,
/// following the same user resolution pattern used in dev-backend.
/// </summary>
public sealed class UserContextService(
    OracleConnectionFactory connectionFactory,
    IWebHostEnvironment environment,
    IConfiguration configuration)
{
    public async Task<(string UserId, bool IsPrivileged)> ResolveUserAsync(
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var userId = ResolveUserId(context);
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new ApiException(StatusCodes.Status401Unauthorized, "Unauthorized",
                "User identity is required. Sign in or provide X-User-Id / LocalTesting:UserId in Development.");
        }

        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT TO_CHAR(GROUPID), ACTIVE_STATUS
            FROM MONICA.RUN_USERS
            WHERE UPPER(TRIM(USERID)) = UPPER(:userId)
            """;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            var groupId = reader.IsDBNull(0) ? string.Empty : reader.GetString(0).Trim();
            var status = reader.IsDBNull(1) ? string.Empty : reader.GetString(1).Trim().ToUpperInvariant();

            if (groupId == "-1" || status != "ACTIVE")
            {
                throw new ApiException(StatusCodes.Status403Forbidden, "Account Inactive",
                    $"User '{userId}' is inactive and cannot access this resource.");
            }

            var isPrivileged = groupId == "0" || groupId == "1";
            return (userId, isPrivileged);
        }

        return (userId, false);
    }

    private string? ResolveUserId(HttpContext context)
    {
        var identity = context.User.Identity;
        var userId = identity?.IsAuthenticated == true
            ? identity.Name?.Split('\\').Last().Trim()
            : null;

        if (string.IsNullOrWhiteSpace(userId) && environment.IsDevelopment())
        {
            if (context.Request.Headers.TryGetValue("X-User-Id", out var headerValues))
            {
                userId = headerValues.FirstOrDefault()?.Trim();
            }

            if (string.IsNullOrWhiteSpace(userId))
            {
                userId = configuration["LocalTesting:UserId"]?.Trim();
            }
        }

        return string.IsNullOrWhiteSpace(userId) ? null : userId;
    }
}
