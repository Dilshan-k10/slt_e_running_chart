using System.ComponentModel.DataAnnotations;

namespace slt_e_running_chart.DTOs;

/// <summary>
/// Physical page layout settings used by the Report Viewer print endpoint.
/// </summary>
public sealed record ReportPrintSettingsDto(
    double PageWidthMm,
    double PageHeightMm,
    double MarginTopMm,
    double MarginBottomMm,
    double MarginLeftMm,
    double MarginRightMm,
    string Orientation);

/// <summary>
/// Initial Report Viewer shell metadata matching GET /Reports/ReportViewer.aspx.
/// </summary>
public sealed record ReportViewerShellDto(
    string ReportName,
    string DataSetName,
    string Title,
    string? ViewType,
    string VisibilityState,
    int TotalPages,
    bool AsyncLoadRequired,
    string AsyncDataEndpoint,
    string ExportEndpoint,
    string PrintEndpoint,
    string KeepAliveEndpoint,
    IReadOnlyList<string> SupportedExportFormats,
    ReportPrintSettingsDto PrintSettings,
    int SessionKeepAliveSeconds);

/// <summary>
/// Report header parameters matching RPT_PARA in ReportsDS.xsd.
/// </summary>
public sealed record ReportParametersDto(
    string Title,
    string? Office,
    string? VehicleNo,
    string? FromDate,
    string? ToDate);

/// <summary>
/// Summary totals for a loaded report dataset.
/// </summary>
public sealed record ReportSummaryDto(
    long TotalRecords,
    decimal TotalMileageKm,
    string? TotalDrivingDuration,
    long MatchedRecords);

/// <summary>
/// Single approved trip row matching RPT_RUNNING_CHART in Running_Chart.rdlc.
/// </summary>
public sealed record RunningChartReportRowDto(
    string VehicleNo,
    string EventDate,
    string? StartTime,
    string? EndTime,
    string? StartLocation,
    string? EndLocation,
    decimal MileageKm,
    string? DrivingDuration,
    int OrderNo,
    string? ApprovedBy,
    string? Purpose,
    string? Comments,
    string? DriverName);

/// <summary>
/// Fuel filling slip record matching RPT_FUELSLIP in ReportsDS.xsd.
/// </summary>
public sealed record FuelSlipReportRowDto(
    long RecId,
    string RefNo,
    string VehicleNo,
    decimal PumpedLiters,
    decimal PumpedValue,
    string? FuelType,
    string PumpedOn,
    string? InvoiceNo,
    string? FuelSupplier,
    string? UpdatedBy);

/// <summary>
/// Asynchronous report data response replacing ReportViewer postback load and pagination.
/// </summary>
public sealed record ReportViewerDataResponseDto(
    string ReportName,
    string DataSetName,
    string Title,
    string? ViewType,
    string VisibilityState,
    DateTime GeneratedAtUtc,
    ReportParametersDto Parameters,
    ReportSummaryDto Summary,
    PagedResultDto<RunningChartReportRowDto>? RunningChartRows,
    FuelSlipReportRowDto? FuelSlip);

/// <summary>
/// Request payload for POST /api/reports/viewer/print.
/// </summary>
public sealed class ReportPrintRequestDto
{
    [StringLength(100, ErrorMessage = "ReportName cannot exceed 100 characters.")]
    public string ReportName { get; set; } = "Running_Chart.rdlc";

    [StringLength(100, ErrorMessage = "DataSetName cannot exceed 100 characters.")]
    public string? DataSetName { get; set; }

    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string? Title { get; set; }

    [StringLength(20, ErrorMessage = "VehicleNo cannot exceed 20 characters.")]
    public string? VehicleNo { get; set; }

    public string? FromDate { get; set; }

    public string? ToDate { get; set; }

    public long? RecId { get; set; }

    [StringLength(100, ErrorMessage = "Search text cannot exceed 100 characters.")]
    public string? Search { get; set; }

    [Range(10, 500, ErrorMessage = "ZoomPercent must be between 10 and 500.")]
    public int ZoomPercent { get; set; } = 100;
}

/// <summary>
/// Printable report payload returned by POST /api/reports/viewer/print.
/// </summary>
public sealed record ReportPrintResponseDto(
    string ReportName,
    string DataSetName,
    string Title,
    int ZoomPercent,
    ReportPrintSettingsDto PrintSettings,
    ReportParametersDto Parameters,
    ReportSummaryDto Summary,
    IReadOnlyList<RunningChartReportRowDto>? RunningChartRows,
    FuelSlipReportRowDto? FuelSlip);

/// <summary>
/// Session keep-alive response matching ReportViewer's 1140s SessionKeepAlive ping.
/// </summary>
public sealed record ReportKeepAliveResponseDto(
    string Status,
    string UserId,
    int KeepAliveIntervalSeconds,
    DateTime ServerTimeUtc);

/// <summary>
/// Region option returned from RUN_REGIONS for Monthly Summary Not Approved reports.
/// </summary>
public sealed record RegionOptionDto(
    string Region,
    string? RegionHeadServiceNo,
    string? RegionHeadName,
    string DisplayLabel);

/// <summary>
/// Regions visible to the logged-in user and whether the region selector is locked to their region.
/// </summary>
public sealed record RegionsListResponseDto(
    bool IsRegionLocked,
    IReadOnlyList<string> AssignedRegions,
    IReadOnlyList<RegionOptionDto> Regions);

public sealed record ReportMonthOptionDto(int Value, string Label);

public sealed record SummaryNotApprovedFiltersDto(
    IReadOnlyList<int> Years,
    IReadOnlyList<ReportMonthOptionDto> Months,
    int SelectedYear,
    int SelectedMonth,
    string? SelectedRegion,
    bool IsRegionLocked,
    IReadOnlyList<RegionOptionDto> Regions);

public sealed class SummaryNotApprovedRequestDto
{
    public int? Year { get; init; }
    public int? Month { get; init; }
    public string? Region { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 25;
}

public sealed record SummaryNotApprovedPopupDto(SummaryNotApprovedResponseDto Report, string ExportUrl);

/// <summary>
/// Single vehicle row in the Monthly Summary Not Approved report (matching ExcelView columns).
/// </summary>
public sealed record SummaryNotApprovedRowDto(
    string VehicleNo,
    string? VehicleType,
    string? RcAppr1Name,
    string? RcAppr2Name,
    string? UserDivision,
    string? UserSection);

/// <summary>
/// Paginated response for GET /api/reports/summary-not-approved.
/// </summary>
public sealed record SummaryNotApprovedResponseDto(
    int Year,
    int Month,
    string Region,
    string Title,
    string FileName,
    PagedResultDto<SummaryNotApprovedRowDto> Report);
