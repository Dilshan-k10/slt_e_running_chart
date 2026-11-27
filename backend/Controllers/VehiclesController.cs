using ERunningChart.Api.Repositories;
using ERunningChart.Api.Services;
using ERunningChart.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace ERunningChart.Api.Controllers;

[ApiController]
[Route("api/vehicles")]
public class VehiclesController(CurrentUserService users, DailyTripRepository repository, HrService hr) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var user = await users.GetAsync(HttpContext, cancellationToken);
        if (user is null) return Unauthorized();
        return Ok(await repository.GetVehiclesAsync(user, cancellationToken));
    }

    [HttpGet("{vehicleNo}")]
    public async Task<IActionResult> GetDetails(string vehicleNo, CancellationToken cancellationToken)
    {
        var user = await users.GetAsync(HttpContext, cancellationToken);
        if (user is null) return Unauthorized();
        var vehicles = await repository.GetVehiclesAsync(user, cancellationToken);
        if (!vehicles.Any(vehicle => vehicle.VehicleNo == vehicleNo)) return NotFound();
        var details = await repository.GetVehicleDetailsAsync(vehicleNo, cancellationToken);
        if (details is not null && string.IsNullOrWhiteSpace(details.CostCentreName)
            && !string.IsNullOrWhiteSpace(details.CostCentre) && hr.IsConfigured)
            details = details with { CostCentreName = await hr.GetCostCentreNameAsync(details.CostCentre, cancellationToken) };
        return details is null ? NotFound() : Ok(details);
    }

    [HttpGet("{vehicleNo}/days")]
    public async Task<IActionResult> GetDays(string vehicleNo, [FromQuery] string? month,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
            return BadRequest("Page must be at least 1 and pageSize must be between 1 and 100.");
        var user = await users.GetAsync(HttpContext, cancellationToken);
        if (user is null) return Unauthorized();
        var vehicles = await repository.GetVehiclesAsync(user, cancellationToken);
        if (!vehicles.Any(v => v.VehicleNo == vehicleNo)) return NotFound();
        DateTime? start = null;
        if (!string.IsNullOrEmpty(month))
        {
            if (!DateTime.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
                || parsed.Year == 9999 && parsed.Month == 12)
                return BadRequest("Month must be in yyyy-MM format.");
            start = parsed;
        }
        return Ok(await repository.GetDaysAsync(vehicleNo, start, page, pageSize, cancellationToken));
    }

    [HttpGet("{vehicleNo}/days/{date}/trips")]
    public async Task<IActionResult> GetTrips(string vehicleNo, string date, CancellationToken cancellationToken)
    {
        var user = await users.GetAsync(HttpContext, cancellationToken);
        if (user is null) return Unauthorized();
        if (!DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var eventDate))
            return BadRequest("Date must be in yyyy-MM-dd format.");
        var vehicles = await repository.GetVehiclesAsync(user, cancellationToken);
        if (!vehicles.Any(v => v.VehicleNo == vehicleNo)) return NotFound();
        return Ok(await repository.GetTripsAsync(vehicleNo, eventDate, cancellationToken));
    }

    [HttpPost("{vehicleNo}/days/{date}/approval")]
    public Task<IActionResult> Approve(string vehicleNo, string date, [FromBody] ApprovalRequest request, CancellationToken cancellationToken)
        => SaveDecision(vehicleNo, date, request, null, cancellationToken);

    [HttpPost("{vehicleNo}/days/{date}/disapprove-all")]
    public Task<IActionResult> DisapproveAll(string vehicleNo, string date, [FromBody] DisapproveAllRequest request, CancellationToken cancellationToken)
        => SaveDecision(vehicleNo, date, null, request, cancellationToken);

    private async Task<IActionResult> SaveDecision(string vehicleNo, string date, ApprovalRequest? approval,
        DisapproveAllRequest? disapproval, CancellationToken cancellationToken)
    {
        var user = await users.GetAsync(HttpContext, cancellationToken);
        if (user is null) return Unauthorized();
        if (!DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var eventDate))
            return BadRequest("Date must be in yyyy-MM-dd format.");
        var vehicles = await repository.GetVehiclesAsync(user, cancellationToken);
        if (!vehicles.Any(v => v.VehicleNo == vehicleNo)) return NotFound();
        try
        {
            await repository.SaveApprovalAsync(vehicleNo, eventDate, user, approval, disapproval, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException error)
        {
            return Conflict(new { message = error.Message });
        }
    }
}
