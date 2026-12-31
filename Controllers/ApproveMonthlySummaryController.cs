using System.Globalization;
using ERunningChart.Api.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

[ApiController]
[Authorize(Roles = $"{RoleNames.SuperAdmin},{RoleNames.Admin},Super admin,Admin")]
[Route("api/monthly-summary")]
public class ApproveMonthlySummaryController(
    ApproveMonthlySummaryService service) : ControllerBase
{
    private const string BannerMessage =
        "Click on each summary row to toggle between APPROVAL status and finally Press APPROVE & SAVE CHANGES button";

    private const string HelpFileRelativePath = "Resources/Monthly Summary Approval Help.pdf";
    private const string HelpFileDownloadName = "Monthly Summary Approval Help.pdf";
    private const string PdfContentType = "application/pdf";
    private const int MinYear = 2000;
    private const int MaxYear = 2100;
    private const int MinMonth = 1;
    private const int MaxMonth = 12;

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] int? year,
        [FromQuery] string? month,
        [FromQuery] string? vehicleNo,
        [FromQuery] string? status,
        CancellationToken cancellationToken) =>
        await ExecuteSearchAsync(year, month, vehicleNo, status, cancellationToken);

   [Authorize(Roles = $"{RoleNames.SuperAdmin},{RoleNames.Admin},Super admin,Admin")]
    [HttpPost("search")]
    public async Task<IActionResult> Search(
        [FromBody] ApproveMonthlySummarySearchRequest? request,
        CancellationToken cancellationToken)
    {
        if (request is null)
            return BadRequest(new { message = "Search criteria (year and month) are required." });

        return await ExecuteSearchAsync(
            request.Year, request.Month, request.VehicleNo, request.Status, cancellationToken);
    }



    [Authorize(Roles = $"{RoleNames.SuperAdmin},{RoleNames.Admin},Super admin,Admin")]

    [HttpGet("history")]
        public async Task<IActionResult> GetHistory(
            [FromQuery] string? vehicleNo,
            [FromQuery] string? lastApprovedSummaryMonth,
            [FromQuery] int? year,
            [FromQuery] string? month,
            CancellationToken cancellationToken)
        {
            var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
            if (user is null)
                return Unauthorized(new { message = "Authentication is required. Please log in first." });

            int? targetYear = null;
            int? targetMonth = null;

            if (!string.IsNullOrWhiteSpace(lastApprovedSummaryMonth))
            {
                var cleaned = lastApprovedSummaryMonth.Trim().Trim('{', '}');
                if (!DateOnly.TryParseExact($"{cleaned}-01", "yyyy-MM-dd", out var parsed))
                    return BadRequest(new { message = "Invalid 'lastApprovedSummaryMonth' format. Expected YYYY-MM." });

                targetYear = parsed.Year;
                targetMonth = parsed.Month;
            }
            else if (year is not null || !string.IsNullOrWhiteSpace(month))
            {
                if (!TryResolveYearMonth(year, month, out var resolvedYear, out var resolvedMonth, out var errorMessage))
                    return BadRequest(new { message = errorMessage });

                targetYear = resolvedYear;
                targetMonth = resolvedMonth;
            }

            try
            {
                var items = await service.GetHistorySlimAsync(user, targetYear, targetMonth, cancellationToken);

                if (!string.IsNullOrWhiteSpace(vehicleNo))
                {
                    var needle = vehicleNo.Trim();
                    items = items
                        .Where(x => x.VehicleNo.Contains(needle, StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                return Ok(items);
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
        }

    [Authorize(Roles = $"{RoleNames.SuperAdmin},{RoleNames.Admin},Super admin,Admin")]
    [HttpPost("approve")]
    public async Task<IActionResult> SaveApproval(
        [FromBody] SaveMonthlySummaryApprovalRequest? request,
        CancellationToken cancellationToken)
    {
        if (request is null || !IsValidYearMonth(request.Year, request.Month))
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

    [AllowAnonymous]
    [HttpGet("help")]
    public IActionResult GetHelp([FromServices] IWebHostEnvironment env)
    {
        var fullPath = ResolveHelpFilePath(env);
        if (fullPath is null)
            return NotFound(new { message = "Monthly Summary Approval Help PDF not found." });

        return PhysicalFile(fullPath, PdfContentType, HelpFileDownloadName);
    }

    private async Task<IActionResult> ExecuteHistoryAsync(
        string? vehicleNo,
        string? lastApprovedSummaryMonth,
        bool slim,
        CancellationToken cancellationToken)
    {
        var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
        if (user is null)
            return Unauthorized(new { message = "Authentication is required. Please log in first." });

        try
        {
            var response = await service.GetHistoryAsync(
                user, vehicleNo, lastApprovedSummaryMonth, cancellationToken);

            if (!slim)
                return Ok(response);

            var data = response.Items
                .Select(x => new SummaryHistoryVehicleMonthDto(x.VehicleNo, x.LastApprovedSummaryMonth))
                .ToList();

            return Ok(data);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
    }

    private async Task<IActionResult> ExecuteSearchAsync(
        int? year,
        string? month,
        string? vehicleNo,
        string? status,
        CancellationToken cancellationToken)
    {
        var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
        if (user is null)
            return Unauthorized();

        if (!TryResolveYearMonth(year, month, out var targetYear, out var targetMonth, out var errorMessage))
            return BadRequest(new { message = errorMessage });

        try
        {
            var items = await service.SearchMonthlySummaryAsync(
                user, targetYear, targetMonth, vehicleNo, status, cancellationToken);
            return Ok(new MonthlySummaryResponseDto(targetYear, targetMonth, BannerMessage, items));
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
        }
    }

    private static string? ResolveHelpFilePath(IWebHostEnvironment env)
    {
        var contentRootPath = Path.Combine(env.ContentRootPath, HelpFileRelativePath);
        if (System.IO.File.Exists(contentRootPath))
            return contentRootPath;

        if (!string.IsNullOrWhiteSpace(env.WebRootPath))
        {
            var webRootPath = Path.Combine(env.WebRootPath, HelpFileRelativePath);
            if (System.IO.File.Exists(webRootPath))
                return webRootPath;
        }

        return null;
    }

    private static bool IsValidYearMonth(int year, int month) =>
        year is >= MinYear and <= MaxYear && month is >= MinMonth and <= MaxMonth;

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
        var defaultYear = now.Month == MinMonth ? now.Year - 1 : now.Year;
        var defaultMonth = now.Month == MinMonth ? MaxMonth : now.Month - 1;

        targetYear = resolvedYear ?? defaultYear;
        targetMonth = resolvedMonth ?? defaultMonth;

        if (!IsValidYearMonth(targetYear, targetMonth))
        {
            errorMessage = $"Year must be between {MinYear} and {MaxYear} and month must be between {MinMonth} and {MaxMonth}.";
            return false;
        }

        return true;
    }
}