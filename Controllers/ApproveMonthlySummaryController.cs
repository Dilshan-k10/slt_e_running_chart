using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Manager")]
[Route("api/monthly-summary")]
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
        [FromQuery] string? vehicleNo,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
        if (user is null)
            return Unauthorized();

        if (!TryResolveYearMonth(year, month, out var targetYear, out var targetMonth, out var errorMessage))
            return BadRequest(new { message = errorMessage });

        try
        {
            var items = await service.SearchMonthlySummaryAsync(user, targetYear, targetMonth, vehicleNo, status, cancellationToken);
            return Ok(new MonthlySummaryResponseDto(targetYear, targetMonth, BannerMessage, items));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
    }
    [Authorize(Roles = "Admin,Manager")]
    [HttpPost("search")]
    public async Task<IActionResult> Search(
        [FromBody] MonthlySummarySearchRequest? request,
        CancellationToken cancellationToken)
    {
        if (request is null)
            return BadRequest(new { message = "Search criteria (year and month) are required." });

        var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
        if (user is null)
            return Unauthorized();

        if (!TryResolveYearMonth(request.Year, request.Month, out var targetYear, out var targetMonth, out var errorMessage))
            return BadRequest(new { message = errorMessage });

        try
        {
            var items = await service.SearchMonthlySummaryAsync(user, targetYear, targetMonth, request.VehicleNo, request.Status, cancellationToken);
            return Ok(new MonthlySummaryResponseDto(targetYear, targetMonth, BannerMessage, items));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
    }
    [Authorize(Roles = "Admin,Manager")]
    [HttpPost("approve")]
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
    [Authorize(Roles = "Admin,Manager")]
    [HttpGet("history")]
    public async Task<IActionResult> GetHistory(CancellationToken cancellationToken)
    {
        var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
        if (user is null)
            return Unauthorized();

        try
        {
            var history = await service.GetHistoryAsync(user, cancellationToken);
            return Ok(history);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpGet("help")]
    public IActionResult GetHelp([FromServices] IWebHostEnvironment env)
    {
        var fullPath = Path.Combine(env.ContentRootPath, HelpFileRelativePath);
        if (!System.IO.File.Exists(fullPath) && !string.IsNullOrWhiteSpace(env.WebRootPath))
            fullPath = Path.Combine(env.WebRootPath, HelpFileRelativePath);

        if (!System.IO.File.Exists(fullPath))
            return NotFound(new { message = "Monthly Summary Approval Help PDF not found." });

        return PhysicalFile(fullPath, "application/pdf", "Monthly Summary Approval Help.pdf");
    }

    private static bool TryResolveYearMonth(
        int? year,
        string? month,
        out int targetYear,
        out int targetMonth,
        out string? errorMessage)
    {
        errorMessage = null;
        int? resolvedYear = year;
        int? resolvedMonth = null;

        if (!string.IsNullOrWhiteSpace(month))
        {
            var cleaned = month.Trim().Trim('{', '}');

            if (int.TryParse(cleaned, out var monthNumber))
            {
                resolvedMonth = monthNumber;
            }
            else if (DateOnly.TryParseExact($"{cleaned}-01", "yyyy-MM-dd", out var parsedMonth))
            {
                resolvedYear ??= parsedMonth.Year;
                resolvedMonth = parsedMonth.Month;
            }
            else if (DateTime.TryParseExact(cleaned, ["MMMM", "MMM"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedMonthName))
            {
                resolvedMonth = parsedMonthName.Month;
            }
            else
            {
                targetYear = 0;
                targetMonth = 0;
                errorMessage = "Invalid 'month' format. Expected month number (1-12), month name (e.g., SEPTEMBER), or YYYY-MM.";
                return false;
            }
        }

        var now = DateTime.Now;
        var defaultYear = now.Month == 1 ? now.Year - 1 : now.Year;
        var defaultMonth = now.Month == 1 ? 12 : now.Month - 1;

        targetYear = resolvedYear ?? defaultYear;
        targetMonth = resolvedMonth ?? defaultMonth;

        if (targetYear < 2000 || targetYear > 2100 || targetMonth < 1 || targetMonth > 12)
        {
            errorMessage = "Year must be between 2000 and 2100 and month must be between 1 and 12.";
            return false;
        }

        return true;
    }
}