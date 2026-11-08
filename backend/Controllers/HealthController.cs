using ERunningChart.Api.DTOs;
using ERunningChart.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERunningChart.Api.Controllers;

[ApiController]
[Route("api/v1/health")]
[Produces("application/json")]
public sealed class HealthController(IHealthService healthService) : ControllerBase
{
    /// <summary>
    /// Reports API liveness without connecting to Oracle or other external services.
    /// </summary>
    [HttpGet(Name = "GetApiHealth")]
    [ProducesResponseType<HealthResponseDto>(StatusCodes.Status200OK)]
    public ActionResult<HealthResponseDto> Get()
    {
        return Ok(healthService.GetStatus());
    }
}
