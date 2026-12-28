using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using ERunningChart.Api.Authorization;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Repositories;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class TankBalanceController(
    ITankBalanceService tankBalanceService,
    MonthlySummaryService monthlySummaryService) : ControllerBase
{
    [HttpGet("tank-balances/vehicles", Name = "GetTankBalanceVehicles")]
    [EndpointSummary("List vehicles available for tank-balance maintenance")]
    [EndpointDescription("Returns non-disposed vehicles the current user is allowed to manage.")]
    [ProducesResponseType<IReadOnlyList<TankBalanceVehicleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IReadOnlyList<TankBalanceVehicleDto>>> GetVehicles(
        CancellationToken cancellationToken)
    {
        var access = await GetAccessAsync(cancellationToken);
        if (access.Result is not null)
        {
            return access.Result;
        }

        return Ok(await tankBalanceService.GetEligibleVehiclesAsync(
            access.UserId!,
            access.GroupId!,
            cancellationToken));
    }

    [HttpGet("vehicles/{vehicleNo}/tank-balance", Name = "GetTankBalance")]
    [EndpointSummary("Get a vehicle's tank balance")]
    [EndpointDescription("Returns the tank balance, as-at date, fuel-consumption rate, and update audit fields for an eligible vehicle.")]
    [ProducesResponseType<TankBalanceResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TankBalanceResponseDto>> GetTankBalance(
        [FromRoute] string vehicleNo,
        CancellationToken cancellationToken)
    {
        var access = await GetAccessAsync(cancellationToken);
        if (access.Result is not null)
        {
            return access.Result;
        }

        var tankBalance = await tankBalanceService.GetTankBalanceAsync(
            vehicleNo.Trim(),
            access.UserId!,
            access.GroupId!,
            cancellationToken);
        if (tankBalance is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Vehicle not found.",
                Detail = "The vehicle is not available to the current user."
            });
        }

        return Ok(tankBalance);
    }

    [HttpPut("vehicles/{vehicleNo}/tank-balance", Name = "UpdateTankBalance")]
    [EndpointSummary("Create or update a vehicle's tank balance")]
    [EndpointDescription("Saves tank litres, the as-at date, and fuel-consumption rate for an eligible vehicle.")]
    [ProducesResponseType<TankBalanceResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TankBalanceResponseDto>> UpdateTankBalance(
        [FromRoute] string vehicleNo,
        [FromBody] UpdateTankBalanceRequestDto request,
        CancellationToken cancellationToken)
    {
        var access = await GetAccessAsync(cancellationToken);
        if (access.Result is not null)
        {
            return access.Result;
        }

        var updatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(updatedBy))
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Authenticated user ID is missing."
            });
        }

        var normalizedVehicleNo = vehicleNo.Trim();
        var saveStatus = await tankBalanceService.SaveTankBalanceAsync(
            normalizedVehicleNo,
            access.UserId!,
            updatedBy,
            access.GroupId!,
            request,
            cancellationToken);

        switch (saveStatus)
        {
            case TankBalanceSaveStatus.VehicleNotEligible:
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Vehicle not found.",
                    Detail = "The vehicle is not available to the current user."
                });
            case TankBalanceSaveStatus.MonthlySummaryExists:
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Tank balance cannot be edited.",
                    Detail = "An existing tank balance cannot be changed after a monthly summary has been approved."
                });
            case TankBalanceSaveStatus.FuelRateUnavailable:
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Fuel-consumption rate is unavailable.",
                    Detail = "The vehicle does not have an owned-vehicle record for storing its fuel-consumption rate."
                });
            case TankBalanceSaveStatus.Saved:
                break;
            default:
                throw new InvalidOperationException(
                    $"Unexpected tank-balance save status: {saveStatus}.");
        }

        var response = await tankBalanceService.GetTankBalanceAsync(
            normalizedVehicleNo,
            access.UserId!,
            access.GroupId!,
            cancellationToken);
        return response is null ? NotFound() : Ok(response);
    }

    private async Task<UserVehicleAccess> GetAccessAsync(CancellationToken cancellationToken)
    {
        var userId = monthlySummaryService.GetUserId(HttpContext);
        if (userId is null)
        {
            return new UserVehicleAccess(null, null, Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Authentication required."
            }));
        }

        var groupId = User.IsInRole(RoleNames.SuperAdmin)
            ? "0"
            : await monthlySummaryService.GetGroupAsync(userId, cancellationToken);
        if (groupId is null)
        {
            return new UserVehicleAccess(null, null, StatusCode(
                StatusCodes.Status403Forbidden,
                new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "Vehicle access is not configured for this user."
                }));
        }

        return new UserVehicleAccess(userId, groupId, null);
    }

    private sealed record UserVehicleAccess(string? UserId, string? GroupId, ActionResult? Result);
}
