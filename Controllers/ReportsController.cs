using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

/// <summary>
/// Provides Report Viewer shell metadata, async report loading, file export (PDF/Excel/Word),
/// print layout payloads, and session keep-alive endpoints.
/// </summary>
[ApiController]
[Route("api/reports/viewer")]
[Produces("application/json")]
public sealed class ReportsController(ReportService reportService) : ControllerBase
{
    /// <summary>
    /// Returns initial Report Viewer shell metadata (replaces GET /Reports/ReportViewer.aspx).
    /// </summary>
    [HttpGet]
    [ProducesResponseType<ReportViewerShellDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ReportViewerShellDto>> GetViewerShell(
        [FromQuery] string reportName = "Running_Chart.rdlc",
        [FromQuery] string? dataSetName = null,
        [FromQuery] string? title = null,
        [FromQuery] string? viewType = null,
        CancellationToken cancellationToken = default)
    {
        var shell = await reportService.GetViewerShellAsync(
            HttpContext,
            reportName,
            dataSetName,
            title,
            viewType,
            cancellationToken);

        return Ok(shell);
    }

    /// <summary>
    /// Asynchronously loads paginated and searchable report rows (replaces ReportViewer Reserved_AsyncLoadTarget).
    /// </summary>
    [HttpGet("data")]
    [ProducesResponseType<ReportViewerDataResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ReportViewerDataResponseDto>> GetReportData(
        [FromQuery] string reportName = "Running_Chart.rdlc",
        [FromQuery] string? dataSetName = null,
        [FromQuery] string? title = null,
        [FromQuery] string? viewType = null,
        [FromQuery] string? vehicleNo = null,
        [FromQuery] string? fromDate = null,
        [FromQuery] string? toDate = null,
        [FromQuery] long? recId = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        var data = await reportService.GetReportDataAsync(
            HttpContext,
            reportName,
            dataSetName,
            title,
            viewType,
            vehicleNo,
            fromDate,
            toDate,
            recId,
            search,
            page,
            pageSize,
            cancellationToken);

        return Ok(data);
    }

    /// <summary>
    /// Exports report data as EXCELOPENXML (.xlsx), PDF (.pdf), or WORDOPENXML (.docx).
    /// </summary>
    [HttpGet("export")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportReport(
        [FromQuery] string? format,
        [FromQuery] string? fileName = null,
        [FromQuery] string reportName = "Running_Chart.rdlc",
        [FromQuery] string? dataSetName = null,
        [FromQuery] string? title = null,
        [FromQuery] string? vehicleNo = null,
        [FromQuery] string? fromDate = null,
        [FromQuery] string? toDate = null,
        [FromQuery] long? recId = null,
        [FromQuery] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var file = await reportService.ExportReportAsync(
            HttpContext,
            format,
            fileName,
            reportName,
            dataSetName,
            title,
            vehicleNo,
            fromDate,
            toDate,
            recId,
            search,
            cancellationToken);

        return File(file.Content, file.ContentType, file.FileName);
    }

    /// <summary>
    /// Returns printable report payload with ReportViewer page dimensions (279.4 mm x 215.9 mm, 25.4 mm margins).
    /// </summary>
    [HttpPost("print")]
    [ProducesResponseType<ReportPrintResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ReportPrintResponseDto>> PrintReport(
        [FromBody] ReportPrintRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var payload = await reportService.BuildPrintPayloadAsync(HttpContext, request, cancellationToken);
        return Ok(payload);
    }

    /// <summary>
    /// Refreshes the Report Viewer session (replaces OpType=SessionKeepAlive, 1140s interval).
    /// </summary>
    [HttpPost("keep-alive")]
    [ProducesResponseType<ReportKeepAliveResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ReportKeepAliveResponseDto>> KeepAlive(
        CancellationToken cancellationToken = default)
    {
        var response = await reportService.KeepAliveAsync(HttpContext, cancellationToken);
        return Ok(response);
    }
}
