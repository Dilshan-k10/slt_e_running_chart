namespace slt_e_running_chart.Services;

public class MonthlySummaryService
{
    public string? GetUserId(HttpContext context)
    {
        var identity = context.User.Identity;
        var userId = identity?.IsAuthenticated == true ? identity.Name?.Split('\\').Last() : null;
        return string.IsNullOrWhiteSpace(userId) ? null : userId.Trim();
    }

}
