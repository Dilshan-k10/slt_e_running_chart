using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

[ApiController]
[Route("api/monthly-summary")]
[Route("api/v1")]
public class ApproveMonthlySummaryController(
    ApproveMonthlySummaryService service) : ControllerBase
{
    private const string BannerMessage =
        "Click on each summary row to toggle between APPROVAL status and finally Press APPROVE & SAVE CHANGES button";

    private const string HelpFileRelativePath = "Resources/Monthly Summary Approval Help.pdf";

   [HttpGet]
[HttpGet("monthly-summaries")]
public async Task<IActionResult> Get(
    [FromQuery] int? year,
    [FromQuery] string? month,
    CancellationToken cancellationToken)
{
    var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
    if (user is null)
        return Unauthorized();

    int? resolvedYear = year;
    int? resolvedMonth = null;

    if (!string.IsNullOrWhiteSpace(month))
    {
        var cleaned = month.Trim().Trim('{', '}');

        if (int.TryParse(cleaned, out var monthNumber))
        {
            // Handles ?month=11
            resolvedMonth = monthNumber;
        }
        else if (DateOnly.TryParseExact($"{cleaned}-01", "yyyy-MM-dd", out var parsedMonth))
        {
            // Handles ?month=2026-11
            resolvedYear ??= parsedMonth.Year;
            resolvedMonth = parsedMonth.Month;
        }
        else
        {
            return BadRequest(new
            {
                message = "Invalid 'month' format. Expected month number (1-12) or YYYY-MM (e.g., 11 or 2026-11)."
            });
        }
    }

    var now = DateTime.Now;
    var defaultYear = now.Month == 1 ? now.Year - 1 : now.Year;
    var defaultMonth = now.Month == 1 ? 12 : now.Month - 1;

    var targetYear = resolvedYear ?? defaultYear;
    var targetMonth = resolvedMonth ?? defaultMonth;

    if (targetYear < 2000 || targetYear > 2100 || targetMonth < 1 || targetMonth > 12)
        return BadRequest(new { message = "Year must be between 2000 and 2100 and month must be between 1 and 12." });

    var items = await service.GetMonthlySummaryAsync(user, targetYear, targetMonth, cancellationToken);
    return Ok(new MonthlySummaryResponseDto(targetYear, targetMonth, BannerMessage, items));
}


    [HttpPost("approve")]
    [HttpPost("monthly-summary-approvals")]
    public async Task<IActionResult> SaveApproval(
        [FromBody] SaveMonthlySummaryApprovalRequest? request,
        CancellationToken cancellationToken)
    {
        if (request is null || request.Year < 2000 || request.Year > 2100 || request.Month < 1 || request.Month > 12)
            return BadRequest(new { message = "Valid year, month (1-12), and decisions are required." });

        if (request.Decisions is null || request.Decisions.Count == 0 ||
            request.Decisions.All(d => string.IsNullOrWhiteSpace(d.VehicleNo)))
            return BadRequest(new { message = "At least one valid vehicle decision is required." });

        var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
        if (user is null)
            return Unauthorized();

        try
        {
            await service.SaveApprovalsAsync(user, request, cancellationToken);
            return NoContent();
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet("history")]
    [HttpGet("monthly-summaries/history")]
    public async Task<IActionResult> GetHistory(CancellationToken cancellationToken)
    {
        var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
        if (user is null)
            return Unauthorized();

        var history = await service.GetHistoryAsync(user, cancellationToken);
        return Ok(history);
    }

    [HttpGet("help")]
    [HttpGet("monthly-summaries/help")]
    public IActionResult GetHelp([FromServices] IWebHostEnvironment env)
    {
        var fullPath = Path.Combine(env.ContentRootPath, HelpFileRelativePath);
        if (!System.IO.File.Exists(fullPath) && !string.IsNullOrWhiteSpace(env.WebRootPath))
            fullPath = Path.Combine(env.WebRootPath, HelpFileRelativePath);

        if (!System.IO.File.Exists(fullPath))
            return NotFound(new { message = "Monthly Summary Approval Help PDF not found." });

        return PhysicalFile(fullPath, "application/pdf", "Monthly Summary Approval Help.pdf");
    }


    [HttpGet("vehicles/{vehicleNo}/monthly-summaries/{month}")]
public async Task<IActionResult> GetVehicleMonthlySummary(
    [FromRoute] string vehicleNo,
    [FromRoute] string month,
    [FromQuery] int? year,
    CancellationToken cancellationToken)
{
    var cleanedVehicleNo = vehicleNo?.Trim().Trim('{', '}');
    if (string.IsNullOrWhiteSpace(cleanedVehicleNo))
        return BadRequest(new { message = "Vehicle number is required." });

    var cleanedMonth = month?.Trim().Trim('{', '}');
    int? resolvedYear = year;
    int resolvedMonth;

    if (string.IsNullOrWhiteSpace(cleanedMonth))
    {
        return BadRequest(new
        {
            message = "Invalid 'month' route value. Expected month number (1-12) or YYYY-MM (e.g., 11 or 2026-11)."
        });
    }

    if (int.TryParse(cleanedMonth, out var monthNumber))
    {
        // Handles /monthly-summaries/11
        resolvedMonth = monthNumber;
    }
    else if (DateOnly.TryParseExact($"{cleanedMonth}-01", "yyyy-MM-dd", out var parsedMonth))
    {
        // Handles /monthly-summaries/2026-11
        resolvedYear ??= parsedMonth.Year;
        resolvedMonth = parsedMonth.Month;
    }
    else
    {
        return BadRequest(new
        {
            message = "Invalid 'month' route value. Expected month number (1-12) or YYYY-MM (e.g., 11 or 2026-11)."
        });
    }

    var now = DateTime.Now;
    var defaultYear = now.Month == 1 ? now.Year - 1 : now.Year;
    var targetYear = resolvedYear ?? defaultYear;

    if (targetYear < 2000 || targetYear > 2100 || resolvedMonth < 1 || resolvedMonth > 12)
        return BadRequest(new { message = "Year must be between 2000 and 2100 and month must be between 1 and 12." });

    var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
    if (user is null)
        return Unauthorized();

    var item = await service.GetVehicleMonthlySummaryAsync(
        user,
        cleanedVehicleNo,
        targetYear,
        resolvedMonth,
        cancellationToken);

    if (item is null)
        return NotFound(new { message = $"Monthly summary not found for vehicle {cleanedVehicleNo} in {targetYear:D4}-{resolvedMonth:D2}." });

    return Ok(item);
}













}

