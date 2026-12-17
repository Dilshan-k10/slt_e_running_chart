using slt_e_running_chart.Repositories;

namespace slt_e_running_chart.Services;

public class MonthlySummaryService(MonthlySummaryRepository repository, IWebHostEnvironment environment, IConfiguration configuration)
{
    public string? GetUserId(HttpContext context)
    {
        var identity = context.User.Identity;
        var userId = identity?.IsAuthenticated == true ? identity.Name?.Split('\\').Last() : null;
        if (string.IsNullOrWhiteSpace(userId) && environment.IsDevelopment())
            userId = configuration["LocalTesting:UserId"];
        return string.IsNullOrWhiteSpace(userId) ? null : userId;
    }

    public Task<string?> GetGroupAsync(string userId, CancellationToken cancellationToken)
        => repository.GetGroupAsync(userId, cancellationToken);
}
