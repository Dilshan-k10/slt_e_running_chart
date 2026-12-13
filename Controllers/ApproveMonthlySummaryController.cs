using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

[ApiController]
[Route("api/monthly-summary")]
public class ApproveMonthlySummaryController(
    ApproveMonthlySummaryService service) : ControllerBase
{
    private const string BannerMessage =
        "Click on each summary row to toggle between APPROVAL status and finally Press APPROVE & SAVE CHANGES button";

    private const string HelpFileRelativePath = "Resources/Monthly Summary Approval Help.pdf";

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] int? year,
        [FromQuery] int? month,
        CancellationToken cancellationToken)
    {
        var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
        if (user is null)
            return Unauthorized();

        var now = DateTime.Now;
        var targetYear = year ?? (now.Month == 1 ? now.Year - 1 : now.Year);
        var targetMonth = month ?? (now.Month == 1 ? 12 : now.Month - 1);

        if (targetYear < 2000 || targetYear > 2100 || targetMonth < 1 || targetMonth > 12)
            return BadRequest(new { message = "Year must be between 2000 and 2100 and month must be between 1 and 12." });

        var items = await service.GetMonthlySummaryAsync(user, targetYear, targetMonth, cancellationToken);
        return Ok(new MonthlySummaryResponseDto(targetYear, targetMonth, BannerMessage, items));
    }

    [HttpPost("approve")]
    public async Task<IActionResult> SaveApproval(
        [FromBody] SaveMonthlySummaryApprovalRequest? request,
        CancellationToken cancellationToken)
    {
        if (request is null || request.Year < 2000 || request.Year > 2100 || request.Month < 1 || request.Month > 12)
            return BadRequest(new { message = "Valid year, month (1-12), and decisions are required." });

        if (request.Decisions is null || request.Decisions.Count == 0)
            return BadRequest(new { message = "At least one vehicle decision is required." });

        var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
        if (user is null)
            return Unauthorized();

        try
        {
            await service.SaveApprovalsAsync(user, request, cancellationToken);
            return NoContent();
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
    public async Task<IActionResult> GetHistory(CancellationToken cancellationToken)
    {
        var user = await service.GetCurrentUserAsync(HttpContext, cancellationToken);
        if (user is null)
            return Unauthorized();

        var history = await service.GetHistoryAsync(user, cancellationToken);
        return Ok(history);
    }

    [HttpGet("help")]
    public IActionResult GetHelp([FromServices] IWebHostEnvironment env)
    {
        var fullPath = Path.Combine(env.ContentRootPath, HelpFileRelativePath);
        if (!System.IO.File.Exists(fullPath))
            fullPath = Path.Combine(env.WebRootPath ?? string.Empty, HelpFileRelativePath);

        if (!System.IO.File.Exists(fullPath))
            return NotFound(new { message = "Monthly Summary Approval Help PDF not found." });

        return PhysicalFile(fullPath, "application/pdf", "Monthly Summary Approval Help.pdf");
    }
}