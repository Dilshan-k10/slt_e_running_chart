using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Repositories;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

[ApiController]
[Route("api/monthly-summary-removal")]
public class MonthlySummaryRemovalController(MonthlySummaryRepository repository, MonthlySummaryService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetVehicles(CancellationToken cancellationToken)
    {
        var userId = service.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        var group = await service.GetGroupAsync(userId, cancellationToken);
        if (group is null) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await repository.GetRemovalVehiclesAsync(userId, group, cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Search([FromBody] MonthlySummarySearchRequest request, CancellationToken cancellationToken)
    {
        var userId = service.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        var vehicleNo = request.VehicleNo.Trim();
        if (vehicleNo.Length == 0) return BadRequest(new { message = "Vehicle number is required." });
        var group = await service.GetGroupAsync(userId, cancellationToken);
        if (group is null) return StatusCode(StatusCodes.Status403Forbidden);
        var vehicles = await repository.GetRemovalVehiclesAsync(userId, group, cancellationToken);
        if (!vehicles.Any(vehicle => vehicle.VehicleNo == vehicleNo)) return NotFound();
        var summaries = await repository.SearchAsync(vehicleNo, userId, group, cancellationToken);
        return Ok(new MonthlySummarySearchResponse(summaries.Count > 0, summaries));
    }
}
