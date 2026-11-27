using ERunningChart.Api.Repositories;
using ERunningChart.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERunningChart.Api.Controllers;

[ApiController]
[Route("api/lookups")]
public class LookupsController(CurrentUserService users, DailyTripRepository repository) : ControllerBase
{
    [HttpGet("trip-purposes")]
    public async Task<IActionResult> GetPurposes(CancellationToken cancellationToken)
    {
        if (await users.GetAsync(HttpContext, cancellationToken) is null) return Unauthorized();
        return Ok(await repository.GetPurposesAsync(cancellationToken));
    }
}
