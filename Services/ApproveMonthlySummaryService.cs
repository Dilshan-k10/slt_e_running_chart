using slt_e_running_chart.DTOs;
using slt_e_running_chart.Repositories;

namespace slt_e_running_chart.Services;

public class ApproveMonthlySummaryService(
    IConfiguration configuration,
    IHostEnvironment environment,
    ApproveMonthlySummaryRepository repository)
{
    private const string CurrentUserCacheKey = "__CurrentUserDto";

    public async Task<CurrentUserDto?> GetCurrentUserAsync(HttpContext httpContext, CancellationToken cancellationToken)
    {
        if (httpContext.Items.TryGetValue(CurrentUserCacheKey, out var cached) && cached is CurrentUserDto cachedUser)
            return cachedUser;

        string? userId = null;

        if (httpContext.Request.Headers.TryGetValue("X-User-Id", out var headerUserId))
            userId = headerUserId.ToString();

        if (string.IsNullOrWhiteSpace(userId) && httpContext.User.Identity?.IsAuthenticated == true)
            userId = httpContext.User.Identity.Name;

        if (string.IsNullOrWhiteSpace(userId) && environment.IsDevelopment())
            userId = configuration["LocalTesting:UserId"];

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

        if (string.Equals(user.RoleName, "Viewer", StringComparison.OrdinalIgnoreCase))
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

    public Task<List<MonthlySummaryItemDto>> GetVehicleMonthlySummariesAsync(
        CurrentUserDto user,
        string vehicleNo,
        bool approvedOnly,
        CancellationToken cancellationToken)
    {
        EnsureCanRead(user);
        return repository.GetVehicleMonthlySummariesAsync(user, vehicleNo, approvedOnly, cancellationToken);
    }

    public Task SaveApprovalsAsync(
        CurrentUserDto user,
        SaveMonthlySummaryApprovalRequest request,
        CancellationToken cancellationToken)
    {
        EnsureCanApprove(user);
        return repository.SaveMonthlySummaryApprovalAsync(user, request, cancellationToken);
    }

    public Task<List<MonthlySummaryHistoryDto>> GetHistoryAsync(
        CurrentUserDto user,
        CancellationToken cancellationToken)
    {
        EnsureCanRead(user);
        return repository.GetMonthlySummaryHistoryAsync(user, cancellationToken);
    }
}