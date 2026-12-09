using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.Authorization;
using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Controllers;

/// <summary>
/// Provides role-protected endpoints to verify cookie authentication and role-based authorization.
/// </summary>
[ApiController]
[Route("api/v1/role-test")]
[Produces("application/json")]
public sealed class RoleTestController : ControllerBase
{
    [Authorize(Roles = RoleNames.SuperAdmin, Policy = RolePolicies.SuperAdmin)]
    [HttpGet("super-admin")]
    [ProducesResponseType<RoleAccessResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<RoleAccessResponseDto> SuperAdminAccess()
    {
        return Ok(BuildResponse("Super Admin Access Granted", RoleNames.SuperAdmin));
    }

    [Authorize(Roles = RoleNames.Admin, Policy = RolePolicies.Admin)]
    [HttpGet("admin")]
    [ProducesResponseType<RoleAccessResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<RoleAccessResponseDto> AdminAccess()
    {
        return Ok(BuildResponse("Admin Access Granted", RoleNames.Admin));
    }

    [Authorize(Roles = RoleNames.UserLevel1, Policy = RolePolicies.UserLevel1)]
    [HttpGet("user-level-1")]
    [ProducesResponseType<RoleAccessResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<RoleAccessResponseDto> UserLevel1Access()
    {
        return Ok(BuildResponse("User Level 1 Access Granted", RoleNames.UserLevel1));
    }

    [Authorize(Roles = RoleNames.UserLevel2, Policy = RolePolicies.UserLevel2)]
    [HttpGet("user-level-2")]
    [ProducesResponseType<RoleAccessResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<RoleAccessResponseDto> UserLevel2Access()
    {
        return Ok(BuildResponse("User Level 2 Access Granted", RoleNames.UserLevel2));
    }

    [Authorize(Roles = RoleNames.Viewer, Policy = RolePolicies.Viewer)]
    [HttpGet("viewer")]
    [ProducesResponseType<RoleAccessResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<RoleAccessResponseDto> ViewerAccess()
    {
        return Ok(BuildResponse("Viewer Access Granted", RoleNames.Viewer));
    }

    private RoleAccessResponseDto BuildResponse(string message, string requiredRole)
    {
        var userRoles = User.FindAll(ClaimTypes.Role)
            .Select(claim => claim.Value)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        var description = RolePolicies.Descriptions.TryGetValue(requiredRole, out var accessDescription)
            ? accessDescription
            : requiredRole;

        return new RoleAccessResponseDto(
            message,
            requiredRole,
            description,
            User.Identity?.Name,
            userRoles);
    }
}
