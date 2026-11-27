using ERunningChart.Api.DTOs;
using ERunningChart.Api.Repositories;
using ERunningChart.Api.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace ERunningChart.Api.Controllers;

[ApiController]
[Route("api/drivers")]
public class DriversController(CurrentUserService users, DailyTripRepository repository, HrService hr) : ControllerBase
{
    [HttpGet("{serviceNo}")]
    public async Task<IActionResult> Get(string serviceNo, CancellationToken cancellationToken)
    {
        if (await users.GetAsync(HttpContext, cancellationToken) is null) return Unauthorized();
        serviceNo = serviceNo.Trim().ToUpperInvariant();
        if (serviceNo.Length == 5) serviceNo = "0" + serviceNo;
        if (serviceNo.Length > 6 || serviceNo.Length == 0) return BadRequest("Invalid driver service number.");
        var name = await repository.GetDriverNameAsync(serviceNo, cancellationToken);
        var manualNameAllowed = string.IsNullOrWhiteSpace(name) && Regex.IsMatch(serviceNo, "^TF[0-9]{4}$");
        if (string.IsNullOrWhiteSpace(name) && !manualNameAllowed)
        {
            if (!hr.IsConfigured) return StatusCode(503, new { message = "HR service is not configured; driver lookup is incomplete." });
            name = await hr.FindDriverAsync(serviceNo, cancellationToken);
        }
        if (string.IsNullOrWhiteSpace(name) && !manualNameAllowed) return NotFound();
        return Ok(new DriverDto(serviceNo, name, manualNameAllowed));
    }
}
