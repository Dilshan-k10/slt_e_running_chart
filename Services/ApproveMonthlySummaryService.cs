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
        string? userId = null;

        if (environment.IsDevelopment())
        {
            userId = configuration["LocalTesting:UserId"];
        }

        if (string.IsNullOrWhiteSpace(userId) && httpContext.Request.Headers.TryGetValue("X-User-Id", out var headerUserId))
        {
            userId = headerUserId.ToString();
        }

        if (string.IsNullOrWhiteSpace(userId) && httpContext.User.Identity?.IsAuthenticated == true)
        {
            userId = httpContext.User.Identity.Name;
        }

        if (string.IsNullOrWhiteSpace(userId))
            return null;

        return await repository.GetUserAsync(userId.Trim(), cancellationToken);
    }

    public Task<List<MonthlySummaryItemDto>> GetMonthlySummaryAsync(
        CurrentUserDto user,
        int year,
        int month,
        CancellationToken cancellationToken) =>
        repository.GetMonthlySummaryAsync(user, year, month, cancellationToken);

    public Task SaveApprovalsAsync(
        CurrentUserDto user,
        SaveMonthlySummaryApprovalRequest request,
        CancellationToken cancellationToken) =>
        repository.SaveMonthlySummaryApprovalAsync(user, request, cancellationToken);

    public Task<List<MonthlySummaryHistoryDto>> GetHistoryAsync(
        CurrentUserDto user,
        CancellationToken cancellationToken) =>
        repository.GetMonthlySummaryHistoryAsync(user, cancellationToken);
}