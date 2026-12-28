using ERunningChart.Api.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Repositories;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

[ApiController]
[Authorize]
[Route("api/fuel-pumps")]
public class FuelPumpsController(FuelPumpRepository repository, MonthlySummaryService userService) : ControllerBase
{
    private static readonly string[] FuelTypes = ["PETROL", "DIESEL", "PETROL 92", "PETROL 95"];

    [HttpGet("vehicles")]
    public async Task<ActionResult<IReadOnlyList<FuelPumpVehicleDto>>> GetVehicles(CancellationToken cancellationToken)
    {
        var userId = userService.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        return Ok(await repository.GetVehiclesAsync(userId, User.IsInRole(RoleNames.SuperAdmin), cancellationToken));
    }

    [HttpPost("search")]
    public async Task<ActionResult<FuelPumpPageDto>> Search([FromBody] FuelPumpSearchRequest request,
        CancellationToken cancellationToken)
    {
        var userId = userService.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        var vehicleNo = request.VehicleNo?.Trim();
        var page = request.Page;
        var pageSize = request.PageSize;
        var sortBy = request.SortBy;
        var sortDir = request.SortDir;
        if (string.IsNullOrEmpty(vehicleNo) || vehicleNo.Length > 20)
            return BadRequest(new { message = "A vehicle number of up to 20 characters is required." });
        if (page < 1 || pageSize < 1 || pageSize > 100)
            return BadRequest(new { message = "Page must be at least 1 and pageSize must be between 1 and 100." });
        if (sortBy is not ("pumpedOn" or "vehicleNo" or "pumpedLiters" or "pumpedValue" or "infoSource") ||
            sortDir is not ("asc" or "desc"))
            return BadRequest(new { message = "Invalid sortBy or sortDir." });
        var isSuperAdmin = User.IsInRole(RoleNames.SuperAdmin);
        if (!await repository.HasVehicleAccessAsync(vehicleNo, userId, isSuperAdmin, cancellationToken)) return NotFound();
        return Ok(await repository.SearchAsync(vehicleNo, userId, isSuperAdmin, page, pageSize, sortBy, sortDir == "desc", cancellationToken));
    }

    [HttpPost("new-entry-form")]
    public async Task<ActionResult<FuelPumpEntryFormDto>> GetNewEntryForm([FromBody] FuelPumpVehicleRequest request, CancellationToken cancellationToken)
    {
        var userId = userService.GetUserId(HttpContext);
        if (userId is null) return Unauthorized();
        var vehicleNo = request.VehicleNo?.Trim();
        if (string.IsNullOrEmpty(vehicleNo) || vehicleNo.Length > 20)
            return BadRequest(new { message = "A vehicle number of up to 20 characters is required." });
        if (!await repository.HasVehicleAccessAsync(vehicleNo, userId, User.IsInRole(RoleNames.SuperAdmin), cancellationToken)) return NotFound();
        return Ok(new FuelPumpEntryFormDto(vehicleNo, DateOnly.FromDateTime(DateTime.Today), FuelTypes));
    }
}
