using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

/// <summary>
/// Looks up driver details by service number for the Trip Info CHECK action.
/// </summary>
[ApiController]
[Authorize]
[Route("api/drivers")]
[Produces("application/json")]
public sealed class DriversController(DailyTripService dailyTripService) : ControllerBase
{
    [HttpGet("{serviceNo}")]
    [ProducesResponseType<DriverLookupDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DriverLookupDto>> LookupDriver(
        string serviceNo,
        CancellationToken cancellationToken = default)
    {
        var driver = await dailyTripService.LookupDriverAsync(HttpContext, serviceNo, cancellationToken);
        return Ok(driver);
    }
}
