using ERunningChart.Api.DTOs;
using ERunningChart.Api.Repositories;

namespace ERunningChart.Api.Services;

public class CurrentUserService(DailyTripRepository repository, IWebHostEnvironment environment, IConfiguration configuration)
{
    public async Task<CurrentUserDto?> GetAsync(HttpContext context, CancellationToken cancellationToken)
    {
        var identity = context.User.Identity;
        var userId = identity?.IsAuthenticated == true ? identity.Name?.Split('\\').Last() : null;
        if (string.IsNullOrWhiteSpace(userId) && environment.IsDevelopment())
            userId = configuration["LocalTesting:UserId"];

        if (string.IsNullOrWhiteSpace(userId)) return null;
        return await repository.GetUserAsync(userId, cancellationToken);
    }
}
