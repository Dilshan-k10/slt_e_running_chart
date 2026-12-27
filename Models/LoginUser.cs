namespace ERunningChart.Api.Models;

public sealed record LoginUser(
    long UserId,
    string Username,
    string PasswordHash,
    string RoleName,
    bool IsActive);
