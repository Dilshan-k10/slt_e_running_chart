using System.Globalization;
using System.Security.Claims;
using ERunningChart.Api.Authorization;
using ERunningChart.Api.DTOs;
using ERunningChart.Api.Models;
using ERunningChart.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace ERunningChart.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType<LoginResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<LoginResponseDto>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<LoginResponseDto>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<LoginResponseDto>> Login(
        [FromBody] LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        var user = await authService.ValidateCredentialsAsync(
            request.Username,
            request.Password,
            cancellationToken);

        if (user is null)
        {
            return Unauthorized(new LoginResponseDto(
                Success: false,
                Message: "Invalid username or password.",
                User: null));
        }

        if (!TryMapRole(user.RoleName, out var role))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new LoginResponseDto(
                Success: false,
                Message: "The account has an unsupported role.",
                User: null));
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString(CultureInfo.InvariantCulture)),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, role)
        };
        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return Ok(new LoginResponseDto(
            Success: true,
            Message: "Login successful.",
            User: new LoginResponseUserDto(user.UserId, user.Username, role)));
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    private static bool TryMapRole(string databaseRole, out string role)
    {
        role = databaseRole.Trim().ToUpperInvariant() switch
        {
            "SUPER ADMIN" => RoleNames.SuperAdmin,
            "ADMIN" => RoleNames.Admin,
            "USER LEVEL 1" => RoleNames.UserLevel1,
            "USER LEVEL 2" => RoleNames.UserLevel2,
            "VIEWER" => RoleNames.Viewer,
            _ => string.Empty
        };

        return role.Length > 0;
    }
}
