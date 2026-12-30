using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

/// <summary>
/// Provides Report Viewer shell metadata, async report loading, file export (PDF/Excel/Word),
/// print layout payloads, and session keep-alive endpoints.
/// </summary>
[ApiController]
[Route("api/reports")]
[Produces("application/json")]
public sealed class ReportsController(ReportService reportService) : ControllerBase
{
    /// <summary>
    /// Returns initial Report Viewer shell metadata (replaces GET /Reports/ReportViewer.aspx).
    /// </summary>
    [HttpGet("viewer")]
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
    [HttpGet("viewer/data")]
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
    [HttpGet("viewer/export")]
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
    [HttpPost("viewer/print")]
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
    [HttpPost("viewer/keep-alive")]
    [ProducesResponseType<ReportKeepAliveResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ReportKeepAliveResponseDto>> KeepAlive(
        CancellationToken cancellationToken = default)
    {
        var response = await reportService.KeepAliveAsync(HttpContext, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Returns selectable regions from RUN_REGIONS filtered according to the signed-in user.
    /// </summary>
    [HttpGet("regions")]
    [Authorize]
    [ProducesResponseType<RegionsListResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<RegionsListResponseDto>> GetRegions(
        CancellationToken cancellationToken = default)
    {
        var regions = await reportService.GetRegionsAsync(HttpContext, cancellationToken);
        return Ok(regions);
    }

    /// <summary>Returns the initial year, month, and region filter options.</summary>
    [HttpGet("summary-not-approved/filters")]
    [Authorize]
    public async Task<ActionResult<SummaryNotApprovedFiltersDto>> GetSummaryNotApprovedFilters(
        CancellationToken cancellationToken)
    {
        var regions = await reportService.GetRegionsAsync(HttpContext, cancellationToken);
        var today = DateTime.Today;
        var previousMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
        var months = Enumerable.Range(1, 12)
            .Select(month => new ReportMonthOptionDto(month,
                System.Globalization.CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month).ToUpperInvariant()))
            .ToArray();

        return Ok(new SummaryNotApprovedFiltersDto(
            [today.Year, today.Year - 1], months, previousMonth.Year, previousMonth.Month,
            regions.Regions.FirstOrDefault()?.Region, regions.IsRegionLocked, regions.Regions));
    }

    /// <summary>Loads the report selected from the filter form.</summary>
    [HttpPost("summary-not-approved")]
    [Authorize]
    public async Task<ActionResult<SummaryNotApprovedPopupDto>> SearchSummaryNotApproved(
        [FromBody] SummaryNotApprovedRequestDto request, CancellationToken cancellationToken)
    {
        if (request.Year is null || request.Month is null || string.IsNullOrWhiteSpace(request.Region))
            return BadRequest(new { message = "Year, month and region are required." });

        var report = await reportService.GetSummaryNotApprovedAsync(HttpContext, request.Year, request.Month,
            request.Region, request.Page, request.PageSize, cancellationToken);
        var query = QueryString.Create(new Dictionary<string, string?>
        {
            ["year"] = report.Year.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["month"] = report.Month.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ["region"] = report.Region
        });
        return Ok(new SummaryNotApprovedPopupDto(report, $"/api/reports/summary-not-approved/export{query}"));
    }

    /// <summary>
    /// Lists vehicles whose monthly summary is not approved for the given year, month, and region.
    /// </summary>
    [HttpGet("summary-not-approved")]
    [Authorize]
    [ProducesResponseType<SummaryNotApprovedResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<SummaryNotApprovedResponseDto>> GetSummaryNotApproved(
        [FromQuery] int? year = null,
        [FromQuery] int? month = null,
        [FromQuery] string? region = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        var result = await reportService.GetSummaryNotApprovedAsync(
            HttpContext,
            year,
            month,
            region,
            page,
            pageSize,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Exports Monthly Summary Not Approved vehicles as MONSUM_NT_APRVD_&lt;REGION&gt;_&lt;YYYYMM&gt;.xlsx.
    /// </summary>
    [HttpGet("summary-not-approved/export")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportSummaryNotApproved(
        [FromQuery] int? year = null,
        [FromQuery] int? month = null,
        [FromQuery] string? region = null,
        CancellationToken cancellationToken = default)
    {
        var file = await reportService.ExportSummaryNotApprovedAsync(
            HttpContext,
            year,
            month,
            region,
            cancellationToken);

        return File(file.Content, file.ContentType, file.FileName);
    }
}
