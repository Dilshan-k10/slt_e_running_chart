using ERunningChart.Api.Models;
using ERunningChart.Api.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ERunningChart.Api.Services;

public sealed class AuthService(
    AuthUserRepository userRepository,
    IPasswordHasher<LoginUser> passwordHasher) : IAuthService
{
    public async Task<LoginUser?> ValidateCredentialsAsync(
        string username,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByUsernameAsync(username.Trim(), cancellationToken);
        if (user is null || !user.IsActive)
        {
            return null;
        }

        var verification = passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            password);

        return verification == PasswordVerificationResult.Failed ? null : user;
    }
}
