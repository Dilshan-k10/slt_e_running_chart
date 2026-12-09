namespace slt_e_running_chart.DTOs;

/// <summary>
/// JSON response returned by role-protected test endpoints.
/// </summary>
public sealed record RoleAccessResponseDto(
    string Message,
    string RequiredRole,
    string AccessDescription,
    string? Username,
    IReadOnlyList<string> UserRoles);
