namespace ERunningChart.Api.DTOs;

public sealed record LoginResponseDto(
    bool Success,
    string Message,
    LoginResponseUserDto? User);

public sealed record LoginResponseUserDto(
    long UserId,
    string Username,
    string Role);
