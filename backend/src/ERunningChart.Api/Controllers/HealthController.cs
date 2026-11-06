using ERunningChart.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ERunningChart.Api.Controllers;

[ApiController]
[Route("api/v1/health")]
[Produces("application/json")]
public sealed class HealthController : ControllerBase
{
    /// <summary>
    /// Reports API liveness without connecting to Oracle or other external services.
    /// </summary>
    [HttpGet(Name = "GetApiHealth")]
    [ProducesResponseType<HealthResponse>(StatusCodes.Status200OK)]
    public ActionResult<HealthResponse> Get()
    {
        return Ok(new HealthResponse("Healthy", "ERunningChart.Api"));
    }
}
