using System.Security.Claims;
using ERunningChart.Api.Authorization;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Repositories;

namespace slt_e_running_chart.Services;

public class ApproveMonthlySummaryService(
    IConfiguration configuration,
    IHostEnvironment environment,
    ApproveMonthlySummaryRepository repository)
{
    private const string CurrentUserCacheKey = "__CurrentUserDto";
    private const string UserIdHeaderName = "X-User-Id";
    private const string LocalTestingUserIdConfigKey = "LocalTesting:UserId";
    private const string ViewerRoleName = "VIEWER";

    public async Task<CurrentUserDto?> GetCurrentUserAsync(HttpContext httpContext, CancellationToken cancellationToken)
    {
        if (httpContext.Items.TryGetValue(CurrentUserCacheKey, out var cached) && cached is CurrentUserDto cachedUser)
            return cachedUser;

        var userId = ResolveUserId(httpContext);
        if (string.IsNullOrWhiteSpace(userId))
            return null;

        var user = await repository.GetUserAsync(userId.Trim(), cancellationToken);
        if (user is null || string.IsNullOrWhiteSpace(user.RoleName))
            return null;

        httpContext.Items[CurrentUserCacheKey] = user;
        return user;
    }

    public void EnsureCanRead(CurrentUserDto user)
    {
        if (string.IsNullOrWhiteSpace(user.RoleName))
            throw new UnauthorizedAccessException("User has no assigned role.");
    }

    public void EnsureCanApprove(CurrentUserDto user)
    {
        EnsureCanRead(user);

        if (string.Equals(user.RoleName, ViewerRoleName, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(user.RoleName, "Viewer", StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("View-only users are not permitted to approve monthly summaries.");
    }

    public Task<List<MonthlySummaryItemDto>> GetMonthlySummaryAsync(
        CurrentUserDto user,
        int year,
        int month,
        CancellationToken cancellationToken)
    {
        EnsureCanRead(user);
        return repository.GetMonthlySummaryAsync(user, year, month, cancellationToken);
    }

    public Task<List<MonthlySummaryItemDto>> SearchMonthlySummaryAsync(
        CurrentUserDto user,
        int year,
        int month,
        string? vehicleNo,
        string? status,
        CancellationToken cancellationToken)
    {
        EnsureCanRead(user);
        return repository.SearchMonthlySummaryAsync(user, year, month, vehicleNo, status, cancellationToken);
    }

    public Task<MonthlySummaryItemDto?> GetVehicleMonthlySummaryAsync(
        CurrentUserDto user,
        string vehicleNo,
        int year,
        int month,
        CancellationToken cancellationToken)
    {
        EnsureCanRead(user);
        return repository.GetVehicleMonthlySummaryAsync(user, vehicleNo, year, month, cancellationToken);
    }

    public Task SaveApprovalsAsync(
        CurrentUserDto user,
        SaveMonthlySummaryApprovalRequest request,
        CancellationToken cancellationToken)
    {
        EnsureCanApprove(user);
        return repository.SaveMonthlySummaryApprovalAsync(user, request, cancellationToken);
    }

    private string? ResolveUserId(HttpContext httpContext)
    {
        if (httpContext.Request.Headers.TryGetValue(UserIdHeaderName, out var headerUserId) &&
            !string.IsNullOrWhiteSpace(headerUserId.ToString()))
            return headerUserId.ToString().Trim();

        var nameIdentifier = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrWhiteSpace(nameIdentifier))
            return nameIdentifier.Trim();

        if (httpContext.User.Identity?.IsAuthenticated == true &&
            !string.IsNullOrWhiteSpace(httpContext.User.Identity.Name))
            return httpContext.User.Identity.Name.Trim();

        return environment.IsDevelopment()
            ? configuration[LocalTestingUserIdConfigKey]?.Trim()
            : null;
    }
}