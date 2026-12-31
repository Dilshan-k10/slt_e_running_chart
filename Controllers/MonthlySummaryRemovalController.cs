using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Antiforgery;
using ERunningChart.Api.Authorization;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Repositories;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.Admin + "," + RoleNames.UserLevel1)]
[Route("api/monthly-summary-removal")]
public class MonthlySummaryRemovalController(MonthlySummaryRepository repository, MonthlySummaryService service,
    MonthlySummaryRemovalRepository removalRepository, IAntiforgery antiforgery) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetVehicles(CancellationToken cancellationToken)
    {
        var userId = service.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        return Ok(await repository.GetRemovalVehiclesAsync(userId, User.IsInRole(RoleNames.SuperAdmin), cancellationToken));
    }

    [HttpPost]
    public async Task<IActionResult> Search([FromBody] MonthlySummaryRemovalSearchRequest request, CancellationToken cancellationToken)
    {
        var userId = service.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        var vehicleNo = request.VehicleNo.Trim();
        if (vehicleNo.Length == 0) return BadRequest(new { message = "Vehicle number is required." });
        var isSuperAdmin = User.IsInRole(RoleNames.SuperAdmin);
        var vehicles = await repository.GetRemovalVehiclesAsync(userId, isSuperAdmin, cancellationToken);
        if (!vehicles.Any(vehicle => vehicle.VehicleNo == vehicleNo)) return NotFound();
        var summaries = await repository.SearchAsync(vehicleNo, userId, isSuperAdmin, cancellationToken);
        var canRemove = User.IsInRole(RoleNames.SuperAdmin) || User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.UserLevel1);
        if (!canRemove) summaries = summaries.Select(summary => summary with { ShowRemoveButton = false }).ToList();
        return Ok(new MonthlySummarySearchResponse(canRemove && summaries.Count > 0, summaries));
    }

    [HttpGet("csrf-token")]
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.Admin + "," + RoleNames.UserLevel1)]
    public IActionResult GetCsrfToken()
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { token = tokens.RequestToken });
    }

    [HttpPost("{yearMonth}/remove")]
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.Admin + "," + RoleNames.UserLevel1)]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> RemoveOne(string yearMonth, [FromBody] MonthlySummaryRemovalRequest request,
        CancellationToken cancellationToken)
    {
        if (!DateTime.TryParseExact(yearMonth, "yyyy-MM", System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out _))
            return Task.FromResult<IActionResult>(BadRequest(new { message = "Year-month must be in yyyy-MM format." }));
        return Remove(request, yearMonth, cancellationToken);
    }

    [HttpPost("remove-all")]
    [Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.Admin + "," + RoleNames.UserLevel1)]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> RemoveAll([FromBody] MonthlySummaryRemovalRequest request, CancellationToken cancellationToken)
        => Remove(request, null, cancellationToken);

    private async Task<IActionResult> Remove(MonthlySummaryRemovalRequest request, string? yearMonth, CancellationToken cancellationToken)
    {
        var userId = service.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        if (System.Text.Encoding.UTF8.GetByteCount(userId) > 10)
            return Conflict(new { message = "The authenticated user ID exceeds the 10-byte audit field. A service-number mapping is required." });
        var vehicleNo = request.VehicleNo.Trim();
        var reason = request.Reason.Trim();
        if (vehicleNo.Length == 0 || reason.Length < 6 || reason.Length > 100)
            return BadRequest(new { message = "Vehicle number and a reason of 6 to 100 characters are required." });
        var result = await removalRepository.RemoveAsync(vehicleNo, yearMonth, userId,
            User.IsInRole(RoleNames.SuperAdmin), reason, cancellationToken);
        return result switch
        {
            RemovalResult.NotAllowed => NotFound(),
            RemovalResult.NotFound => NotFound(),
            RemovalResult.NotLatest => Conflict(new { message = "Only the latest monthly summary can be removed individually." }),
            _ => NoContent()
        };
    }
}
