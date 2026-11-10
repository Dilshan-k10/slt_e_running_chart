using ERunningChart.Api.DTOs;
using ERunningChart.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ERunningChart.Api.Controllers;

[ApiController]
[Route("api/v1/health")]
[Produces("application/json")]
public sealed class HealthController(HealthService healthService) : ControllerBase
{
    /// <summary>
    /// Reports whether the API is running.
    /// </summary>
    [HttpGet(Name = "GetApiHealth")]
    [ProducesResponseType<HealthResponseDto>(StatusCodes.Status200OK)]
    public ActionResult<HealthResponseDto> Get()
    {
        return Ok(healthService.GetStatus());
    }
}
