using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

/// <summary>
/// Returns selectable trip purposes for the Trip Info approval grid.
/// </summary>
[ApiController]
[Authorize]
[Route("api/trip-purposes")]
[Produces("application/json")]
public sealed class TripPurposesController(DailyTripService dailyTripService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TripPurposeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<TripPurposeDto>>> GetTripPurposes(CancellationToken cancellationToken = default)
    {
        var purposes = await dailyTripService.GetTripPurposesAsync(HttpContext, cancellationToken);
        return Ok(purposes);
    }
}
