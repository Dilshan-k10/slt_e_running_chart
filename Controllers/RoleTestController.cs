using System.Security.Claims;
using ERunningChart.Api.Authorization;
using ERunningChart.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERunningChart.Api.Controllers;

[ApiController]
[Route("api/v1/role-test")]
[Produces("application/json")]
public sealed class RoleTestController : ControllerBase
{
    [Authorize(Roles = RoleNames.SuperAdmin, Policy = RolePolicies.SuperAdmin)]
    [HttpGet("super-admin")]
    public ActionResult<RoleAccessResponseDto> SuperAdminAccess() =>
        Ok(BuildResponse("Super Admin Access Granted", RoleNames.SuperAdmin));

    [Authorize(Roles = RoleNames.Admin, Policy = RolePolicies.Admin)]
    [HttpGet("admin")]
    public ActionResult<RoleAccessResponseDto> AdminAccess() =>
        Ok(BuildResponse("Admin Access Granted", RoleNames.Admin));

    [Authorize(Roles = RoleNames.UserLevel1, Policy = RolePolicies.UserLevel1)]
    [HttpGet("user-level-1")]
    public ActionResult<RoleAccessResponseDto> UserLevel1Access() =>
        Ok(BuildResponse("User Level 1 Access Granted", RoleNames.UserLevel1));

    [Authorize(Roles = RoleNames.UserLevel2, Policy = RolePolicies.UserLevel2)]
    [HttpGet("user-level-2")]
    public ActionResult<RoleAccessResponseDto> UserLevel2Access() =>
        Ok(BuildResponse("User Level 2 Access Granted", RoleNames.UserLevel2));

    [Authorize(Roles = RoleNames.Viewer, Policy = RolePolicies.Viewer)]
    [HttpGet("viewer")]
    public ActionResult<RoleAccessResponseDto> ViewerAccess() =>
        Ok(BuildResponse("Viewer Access Granted", RoleNames.Viewer));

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
