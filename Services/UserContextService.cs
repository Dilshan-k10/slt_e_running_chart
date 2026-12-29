using ERunningChart.Api.Authorization;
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
    public sealed record UserReportAccessContext(
        string UserId,
        string GroupId,
        bool CanAccessAllRegions,
        IReadOnlyList<string> AssignedRegions);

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

        var hasPrivilegedRole = context.User.IsInRole(RoleNames.SuperAdmin)
            || context.User.IsInRole(RoleNames.Admin);

        await using var connection = await connectionFactory.OpenConnectionAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.BindByName = true;
        command.CommandText = """
            SELECT TO_CHAR(GROUPID), ACTIVE_STATUS
            FROM RUN_USERS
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

            var isPrivileged = hasPrivilegedRole || groupId == "0" || groupId == "1";
            return (userId, isPrivileged);
        }

        return (userId, hasPrivilegedRole);
    }

    public async Task<UserReportAccessContext> ResolveReportAccessAsync(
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
            FROM RUN_USERS
            WHERE UPPER(TRIM(USERID)) = UPPER(:userId)
            """;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;

        string? groupId = null;
        await using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            if (await reader.ReadAsync(cancellationToken))
            {
                groupId = reader.IsDBNull(0) ? string.Empty : reader.GetString(0).Trim();
                var status = reader.IsDBNull(1) ? string.Empty : reader.GetString(1).Trim().ToUpperInvariant();

                if (groupId == "-1" || status != "ACTIVE")
                {
                    throw new ApiException(StatusCodes.Status403Forbidden, "Account Inactive",
                        $"User '{userId}' is inactive and cannot access this resource.");
                }
            }
        }

        if (groupId is "0" or "1" or "3"
            || context.User.IsInRole(RoleNames.SuperAdmin)
            || context.User.IsInRole(RoleNames.Admin)
            || context.User.IsInRole(RoleNames.Viewer))
        {
            var resolvedGroup = groupId ?? (context.User.IsInRole(RoleNames.SuperAdmin) ? "0"
                : context.User.IsInRole(RoleNames.Admin) ? "1" : "3");
            return new UserReportAccessContext(userId, resolvedGroup, CanAccessAllRegions: true, []);
        }

        command.Parameters.Clear();
        command.CommandText = """
            SELECT REGION
            FROM RUN_REGIONS
            WHERE UPPER(TRIM(REGION_HEAD_SVCNO)) = UPPER(:userId)
            ORDER BY REGION
            """;
        command.Parameters.Add("userId", OracleDbType.Varchar2).Value = userId;

        var regions = new List<string>();
        await using (var regionReader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await regionReader.ReadAsync(cancellationToken))
            {
                if (!regionReader.IsDBNull(0))
                {
                    regions.Add(regionReader.GetString(0).Trim());
                }
            }
        }

        if (regions.Count > 0)
        {
            return new UserReportAccessContext(userId, "GM", CanAccessAllRegions: false, regions);
        }

        throw new ApiException(StatusCodes.Status403Forbidden, "Access Denied",
            $"User '{userId}' does not have permission to view Monthly Summary Not Approved reports.");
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
