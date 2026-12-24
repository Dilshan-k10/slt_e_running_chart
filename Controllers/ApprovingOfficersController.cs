using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ERunningChart.Api.Authorization;
using slt_e_running_chart.Repositories;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

[ApiController]
[Authorize]
[Route("api/approving-officers")]
public class ApprovingOfficersController(MonthlySummaryRepository repository, MonthlySummaryService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var userId = service.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        if (User.IsInRole(RoleNames.SuperAdmin))
            return Ok(await repository.GetAllVehicleApproversAsync(cancellationToken));
        return Ok(await repository.GetApproversAsync(userId, cancellationToken));
    }

    [HttpGet("all-vehicles")]
    [Authorize(Roles = RoleNames.SuperAdmin)]
    public async Task<IActionResult> GetAllVehicles(CancellationToken cancellationToken)
    {
        var userId = service.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        return Ok(await repository.GetAllVehicleApproversAsync(cancellationToken));
    }
}
