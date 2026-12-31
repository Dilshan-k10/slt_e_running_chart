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
    public async Task<CurrentUserDto?> GetCurrentUserAsync(HttpContext httpContext, CancellationToken cancellationToken)
{
    const string currentUserCacheKey = "__CurrentUserDto";

    if (httpContext.Items.TryGetValue(currentUserCacheKey, out var cached) && cached is CurrentUserDto cachedUser)
        return cachedUser;

    var userId = ResolveUserId(httpContext);
    if (string.IsNullOrWhiteSpace(userId))
        return null;

    var user = await repository.GetUserAsync(userId.Trim(), cancellationToken);
    if (user is null || string.IsNullOrWhiteSpace(user.RoleName))
        return null;

    var claimServiceNo = httpContext.User.FindFirstValue(ClaimTypes.Name)?.Trim();
    var effectiveServiceNo = !string.IsNullOrWhiteSpace(claimServiceNo)
        ? claimServiceNo
        : user.ServiceNo;

    var scopedUser = effectiveServiceNo is null
        ? user
        : user with { ServiceNo = effectiveServiceNo };

    httpContext.Items[currentUserCacheKey] = scopedUser;
    return scopedUser;
}

    public void EnsureCanRead(CurrentUserDto user)
    {
        if (string.IsNullOrWhiteSpace(user.RoleName))
            throw new UnauthorizedAccessException("User has no assigned role.");
    }

    public void EnsureCanApprove(CurrentUserDto user)
    {
        EnsureCanRead(user);

        if (string.Equals(user.RoleName.Trim(), RoleNames.Viewer, StringComparison.OrdinalIgnoreCase))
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

    public Task<List<SummaryHistoryVehicleMonthDto>> GetHistorySlimAsync(
        CurrentUserDto user,
        int? year,
        int? month,
        CancellationToken cancellationToken)
    {
        EnsureCanRead(user);
        return repository.GetSummaryHistoryAsync(user, year, month, cancellationToken);
    }

    public async Task<SummaryHistoryResponseDto> GetHistoryAsync(
        CurrentUserDto user,
        string? vehicleNo,
        string? lastApprovedSummaryMonth,
        CancellationToken cancellationToken)
    {
        EnsureCanRead(user);

        var (year, month) = ParseYearMonth(lastApprovedSummaryMonth);
        var slimItems = await repository.GetSummaryHistoryAsync(user, year, month, cancellationToken);

        var filteredItems = string.IsNullOrWhiteSpace(vehicleNo)
            ? slimItems
            : slimItems
                .Where(x => x.VehicleNo.Contains(vehicleNo.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

        var items = filteredItems
            .Select(x =>
            {
                var (parsedYear, parsedMonth) = ParseYearMonth(x.LastApprovedSummaryMonth);
                return new SummaryHistoryItemDto(
                    VehicleNo: x.VehicleNo,
                    LastApprovedSummaryMonth: x.LastApprovedSummaryMonth,
                    VehicleType: null,
                    LastApprovedYear: parsedYear ?? 0,
                    LastApprovedMonth: parsedMonth ?? 0,
                    ApprovedOn: null,
                    ApprovedBy: null);
            })
            .ToList();

        return new SummaryHistoryResponseDto(items.Count, items);
    }

    private static (int? Year, int? Month) ParseYearMonth(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return (null, null);

        var cleaned = value.Trim().Trim('{', '}');
        if (DateOnly.TryParseExact($"{cleaned}-01", "yyyy-MM-dd", out var parsed))
            return (parsed.Year, parsed.Month);

        return (null, null);
    }

    private string? ResolveUserId(HttpContext httpContext)
    {
        var nameIdentifier = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrWhiteSpace(nameIdentifier))
            return nameIdentifier.Trim();

        if (httpContext.User.Identity?.IsAuthenticated == true &&
            !string.IsNullOrWhiteSpace(httpContext.User.Identity.Name))
            return httpContext.User.Identity.Name.Trim();

        if (!environment.IsDevelopment())
            return null;

        if (httpContext.Request.Headers.TryGetValue("X-User-Id", out var headerUserId) &&
            !string.IsNullOrWhiteSpace(headerUserId.ToString()))
            return headerUserId.ToString().Trim();

        return configuration["LocalTesting:UserId"]?.Trim();
    }
}