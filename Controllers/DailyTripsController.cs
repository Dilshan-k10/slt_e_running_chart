using ERunningChart.Api.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

/// <summary>
/// Provides endpoints for searching daily mileages, viewing trip info, and approving/disapproving/removing daily trips.
/// </summary>
[ApiController]
[Authorize]
[Route("api/daily-trips")]
[Produces("application/json")]
public sealed class DailyTripsController(DailyTripService dailyTripService) : ControllerBase
{
    /// <summary>
    /// Searches daily mileage records for an assigned vehicle with optional month filter, sorting, and pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<DailyMileageSearchResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DailyMileageSearchResponseDto>> SearchDailyMileages(
        [FromQuery] string? vehicleNo,
        [FromQuery] string? month = null,
        [FromQuery] string sortBy = "eventDate",
        [FromQuery] string sortDir = "desc",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await dailyTripService.SearchDailyMileagesAsync(
            HttpContext,
            vehicleNo,
            month,
            sortBy,
            sortDir,
            page,
            pageSize,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Returns day summary and individual trip rows for a specific vehicle and date (yyyy-MM-dd).
    /// </summary>
    [HttpGet("{vehicleNo}/{date}/trips")]
    [ProducesResponseType<DayTripsResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DayTripsResponseDto>> GetTripsForDay(
        string vehicleNo,
        string date,
        CancellationToken cancellationToken = default)
    {
        var result = await dailyTripService.GetTripsForDayAsync(HttpContext, vehicleNo, date, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Approves or disapproves individual trips and saves driver/purpose/comment details for a day.
    /// </summary>
    [HttpPost("{vehicleNo}/{date}/approval")]
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.Admin + "," + RoleNames.UserLevel1 + "," + RoleNames.UserLevel2)]
    [ProducesResponseType<DailyMileageSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<DailyMileageSummaryDto>> ApproveDailyTrips(
        string vehicleNo,
        string date,
        [FromBody] ApproveDailyTripsRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var updated = await dailyTripService.ApproveDailyTripsAsync(
            HttpContext,
            vehicleNo,
            date,
            request,
            cancellationToken);

        return Ok(updated);
    }

    /// <summary>
    /// Marks all trips for the selected vehicle and date as disapproved.
    /// </summary>
    [HttpPost("{vehicleNo}/{date}/disapprove-all")]
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.Admin + "," + RoleNames.UserLevel1 + "," + RoleNames.UserLevel2)]
    [ProducesResponseType<DailyMileageSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<DailyMileageSummaryDto>> DisapproveAllTrips(
        string vehicleNo,
        string date,
        [FromBody] DisapproveAllTripsRequestDto? request = null,
        CancellationToken cancellationToken = default)
    {
        var updated = await dailyTripService.DisapproveAllTripsAsync(
            HttpContext,
            vehicleNo,
            date,
            request ?? new DisapproveAllTripsRequestDto(),
            cancellationToken);

        return Ok(updated);
    }

    /// <summary>
    /// Archives and removes unapproved daily mileage and trip records for a specific vehicle and date.
    /// </summary>
    [HttpPost("{vehicleNo}/{date}/remove")]
    [HttpDelete("{vehicleNo}/{date}")]
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.Admin + "," + RoleNames.UserLevel1 + "," + RoleNames.UserLevel2)]
    [ProducesResponseType<RemoveTripResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<RemoveTripResponseDto>> RemoveDailyTrips(
        string vehicleNo,
        string date,
        [FromBody] RemoveTripRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var result = await dailyTripService.RemoveDailyTripsAsync(
            HttpContext,
            vehicleNo,
            date,
            request,
            cancellationToken);

        return Ok(result);
    }
}
