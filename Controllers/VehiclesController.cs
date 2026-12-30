using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

/// <summary>
/// Provides reusable vehicle catalog endpoints and user-assigned vehicle lookups.
/// </summary>
[ApiController]
[Authorize]
[Route("api/vehicles")]
[Produces("application/json")]
public sealed class VehiclesController(VehicleService vehicleService) : ControllerBase
{
    /// <summary>
    /// Reusable endpoint returning all active/filtered vehicles across the system with pagination.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<PagedResultDto<VehicleSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResultDto<VehicleSummaryDto>>> GetAllVehicles(
        [FromQuery] string? search = null,
        [FromQuery] string? vehicleType = null,
        [FromQuery] string? category = null,
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await vehicleService.GetAllVehiclesAsync(
            HttpContext,
            search,
            vehicleType,
            category,
            status,
            page,
            pageSize,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Returns paginated vehicles assigned to the logged-in user for Approve Daily Trips.
    /// </summary>
    [HttpGet("assigned")]
    [HttpGet("approvable")]
    [ProducesResponseType<PagedResultDto<AssignedVehicleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResultDto<AssignedVehicleDto>>> GetAssignedVehicles(
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await vehicleService.GetAssignedVehiclesAsync(HttpContext, search, page, pageSize, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Returns cost centre, category, owner, and allocation metadata for an assigned vehicle.
    /// </summary>
    [HttpGet("{vehicleNo}")]
    [ProducesResponseType<VehicleDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VehicleDetailsDto>> GetVehicleDetails(
        string vehicleNo,
        CancellationToken cancellationToken = default)
    {
        var details = await vehicleService.GetVehicleDetailsAsync(HttpContext, vehicleNo, cancellationToken);
        return Ok(details);
    }
}
