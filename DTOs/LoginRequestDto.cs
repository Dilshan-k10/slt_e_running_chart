using System.ComponentModel.DataAnnotations;

namespace ERunningChart.Api.DTOs;

public sealed class LoginRequestDto
{
    [Required]
    public string Username { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}
