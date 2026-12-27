namespace ERunningChart.Api.DTOs;

public sealed record RoleAccessResponseDto(
    string Message,
    string RequiredRole,
    string AccessDescription,
    string? Username,
    IReadOnlyList<string> UserRoles);
