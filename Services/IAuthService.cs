using ERunningChart.Api.Models;

namespace ERunningChart.Api.Services;

public interface IAuthService
{
    Task<LoginUser?> ValidateCredentialsAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default);
}
