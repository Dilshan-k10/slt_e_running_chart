using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.Repositories;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

[ApiController]
[Route("e-RunningChart/Approvers")]
public class ApprovingOfficersController(MonthlySummaryRepository repository, MonthlySummaryService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var userId = service.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        return Ok(await repository.GetApproversAsync(userId, cancellationToken));
    }

    [HttpGet("all-vehicles")]
    public async Task<IActionResult> GetAllVehicles(CancellationToken cancellationToken)
    {
        var userId = service.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        var group = await service.GetGroupAsync(userId, cancellationToken);
        if (group != "0") return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await repository.GetAllVehicleApproversAsync(cancellationToken));
    }
}
