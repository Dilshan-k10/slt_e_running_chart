using System.Globalization;
using System.Text.RegularExpressions;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Models;
using slt_e_running_chart.Repositories;

namespace slt_e_running_chart.Services;

/// <summary>
/// Validates Report Viewer shell, async data load, export, print, and keep-alive requests.
/// </summary>
public sealed partial class ReportService(
    ReportRepository reportRepository,
    VehicleRepository vehicleRepository,
    UserContextService userContextService)
{
    public const int KeepAliveIntervalSeconds = 1140;

    public static readonly ReportPrintSettingsDto DefaultPrintSettings = new(
        PageWidthMm: 279.4,
        PageHeightMm: 215.9,
        MarginTopMm: 25.4,
        MarginBottomMm: 25.4,
        MarginLeftMm: 25.4,
        MarginRightMm: 25.4,
        Orientation: "Landscape");

    private static readonly IReadOnlyList<string> SupportedFormats =
    [
        "EXCELOPENXML",
        "PDF",
        "WORDOPENXML"
    ];

    private static readonly Dictionary<string, string> ReportToDefaultDataSet = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Running_Chart.rdlc"] = "RPT_RUNNING_CHART",
        ["FuelSlip.rdlc"] = "RPT_FUELSLIP"
    };

    [GeneratedRegex("[^A-Za-z0-9._-]", RegexOptions.CultureInvariant)]
    private static partial Regex UnsafeFileNamePattern();

    public async Task<ViewRunningChartPageDto> GetViewRunningChartPageAsync(
        HttpContext context,
        string? search,
        CancellationToken cancellationToken)
    {
        if (search?.Length > 50)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Validation Failed",
                "Query parameter 'search' cannot exceed 50 characters.");
        }

        var (userId, isPrivileged) = await userContextService.ResolveUserAsync(context, cancellationToken);
        var vehicles = await vehicleRepository.GetAllAssignedVehiclesAsync(userId, isPrivileged, search, cancellationToken);

        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);

        return new ViewRunningChartPageDto(
            UserId: userId,
            ReportName: "Running_Chart.rdlc",
            DataSetName: "RPT_RUNNING_CHART",
            DefaultFromDate: monthStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            DefaultToDate: today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            DefaultFromDateDisplay: monthStart.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            DefaultToDateDisplay: today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            Vehicles: vehicles);
    }

    public async Task<ViewRunningChartResponseDto> GenerateViewRunningChartAsync(
        HttpContext context,
        ViewRunningChartRequestDto request,
        CancellationToken cancellationToken)
    {
        var (userId, isPrivileged) = await userContextService.ResolveUserAsync(context, cancellationToken);
        var normalizedVehicleNo = RequestValidationHelper.NormalizeVehicleNo(request.VehicleNo);
        var fromDate = ParseFlexibleReportDate(request.FromDate, "fromDate");
        var toDate = ParseFlexibleReportDate(request.ToDate, "toDate");

        var loaded = await LoadRunningChartByDatesAsync(
            userId,
            isPrivileged,
            normalizedVehicleNo,
            fromDate,
            toDate,
            title: null,
            search: null,
            cancellationToken);

        var viewType = string.IsNullOrWhiteSpace(request.ViewType) ? string.Empty : request.ViewType.Trim();
        var isoFrom = fromDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var isoTo = toDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var viewerQueryUrl =
            $"/api/reports/viewer?reportName={Uri.EscapeDataString("Running_Chart.rdlc")}" +
            $"&dataSetName={Uri.EscapeDataString("RPT_RUNNING_CHART")}" +
            $"&title={Uri.EscapeDataString(loaded.Parameters.Title)}" +
            $"&viewtype={Uri.EscapeDataString(viewType)}";

        var viewerDataQueryUrl =
            $"/api/reports/viewer/data?reportName={Uri.EscapeDataString("Running_Chart.rdlc")}" +
            $"&dataSetName={Uri.EscapeDataString("RPT_RUNNING_CHART")}" +
            $"&vehicleNo={Uri.EscapeDataString(loaded.Vehicle.VehicleNo)}" +
            $"&fromDate={isoFrom}&toDate={isoTo}" +
            $"&title={Uri.EscapeDataString(loaded.Parameters.Title)}" +
            $"&viewtype={Uri.EscapeDataString(viewType)}";

        return new ViewRunningChartResponseDto(
            UserId: userId,
            Vehicle: loaded.Vehicle,
            FromDate: isoFrom,
            ToDate: isoTo,
            HasRecords: loaded.Rows.Count > 0,
            Parameters: loaded.Parameters,
            Summary: loaded.Summary,
            ReportViewer: new ReportViewerLaunchDto(
                ReportName: "Running_Chart.rdlc",
                DataSetName: "RPT_RUNNING_CHART",
                Title: loaded.Parameters.Title,
                ViewType: viewType,
                OpenInNewWindow: true,
                WindowTarget: "_blank",
                ViewerShellEndpoint: "/api/reports/viewer",
                ViewerDataEndpoint: "/api/reports/viewer/data",
                ExportEndpoint: "/api/reports/viewer/export",
                PrintEndpoint: "/api/reports/viewer/print",
                ViewerQueryUrl: viewerQueryUrl,
                ViewerDataQueryUrl: viewerDataQueryUrl));
    }

    public async Task<ReportViewerShellDto> GetViewerShellAsync(
        HttpContext context,
        string? reportName,
        string? dataSetName,
        string? title,
        string? viewType,
        CancellationToken cancellationToken)
    {
        await userContextService.ResolveUserAsync(context, cancellationToken);
        var (canonicalReport, canonicalDataSet) = ValidateReportAndDataSet(reportName, dataSetName);

        var resolvedTitle = string.IsNullOrWhiteSpace(title)
            ? GetDefaultTitle(canonicalReport)
            : ValidateTitle(title);

        return new ReportViewerShellDto(
            canonicalReport,
            canonicalDataSet,
            resolvedTitle,
            string.IsNullOrWhiteSpace(viewType) ? null : viewType.Trim(),
            VisibilityState: "None",
            TotalPages: 0,
            AsyncLoadRequired: true,
            AsyncDataEndpoint: "/api/reports/viewer/data",
            ExportEndpoint: "/api/reports/viewer/export",
            PrintEndpoint: "/api/reports/viewer/print",
            KeepAliveEndpoint: "/api/reports/viewer/keep-alive",
            SupportedExportFormats: SupportedFormats,
            PrintSettings: DefaultPrintSettings,
            SessionKeepAliveSeconds: KeepAliveIntervalSeconds);
    }

    public async Task<ReportViewerDataResponseDto> GetReportDataAsync(
        HttpContext context,
        string? reportName,
        string? dataSetName,
        string? title,
        string? viewType,
        string? vehicleNo,
        string? fromDate,
        string? toDate,
        long? recId,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        RequestValidationHelper.ValidatePaging(page, pageSize);
        var (userId, isPrivileged) = await userContextService.ResolveUserAsync(context, cancellationToken);
        var (canonicalReport, canonicalDataSet) = ValidateReportAndDataSet(reportName, dataSetName);

        if (search?.Length > 100)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Validation Failed",
                "Query parameter 'search' cannot exceed 100 characters.");
        }

        if (canonicalReport == "Running_Chart.rdlc")
        {
            var loaded = await LoadRunningChartAsync(
                userId, isPrivileged, vehicleNo, fromDate, toDate, title, search, cancellationToken);

            var pagedItems = loaded.Rows
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToArray();

            var paged = PagedResultDto<RunningChartReportRowDto>.Create(
                pagedItems,
                page,
                pageSize,
                loaded.Rows.Count);

            return new ReportViewerDataResponseDto(
                canonicalReport,
                canonicalDataSet,
                loaded.Parameters.Title,
                string.IsNullOrWhiteSpace(viewType) ? null : viewType.Trim(),
                VisibilityState: "Visible",
                GeneratedAtUtc: DateTime.UtcNow,
                Parameters: loaded.Parameters,
                Summary: loaded.Summary,
                RunningChartRows: paged,
                FuelSlip: null);
        }

        var fuelSlip = await LoadFuelSlipAsync(userId, isPrivileged, recId, title, cancellationToken);
        return new ReportViewerDataResponseDto(
            canonicalReport,
            canonicalDataSet,
            fuelSlip.Parameters.Title,
            string.IsNullOrWhiteSpace(viewType) ? null : viewType.Trim(),
            VisibilityState: "Visible",
            GeneratedAtUtc: DateTime.UtcNow,
            Parameters: fuelSlip.Parameters,
            Summary: fuelSlip.Summary,
            RunningChartRows: null,
            FuelSlip: fuelSlip.Row);
    }

    public async Task<ReportExportBuilder.ExportedFile> ExportReportAsync(
        HttpContext context,
        string? format,
        string? fileName,
        string? reportName,
        string? dataSetName,
        string? title,
        string? vehicleNo,
        string? fromDate,
        string? toDate,
        long? recId,
        string? search,
        CancellationToken cancellationToken)
    {
        var normalizedFormat = NormalizeExportFormat(format);
        var (userId, isPrivileged) = await userContextService.ResolveUserAsync(context, cancellationToken);
        var (canonicalReport, _) = ValidateReportAndDataSet(reportName, dataSetName);

        var defaultBaseName = Path.GetFileNameWithoutExtension(canonicalReport);
        var safeBaseName = SanitizeFileName(fileName, defaultBaseName);

        if (canonicalReport == "Running_Chart.rdlc")
        {
            var loaded = await LoadRunningChartAsync(
                userId, isPrivileged, vehicleNo, fromDate, toDate, title, search, cancellationToken);

            return ReportExportBuilder.Build(
                normalizedFormat,
                safeBaseName,
                loaded.Parameters,
                loaded.Summary,
                loaded.Rows,
                null);
        }

        var fuelSlip = await LoadFuelSlipAsync(userId, isPrivileged, recId, title, cancellationToken);
        return ReportExportBuilder.Build(
            normalizedFormat,
            safeBaseName,
            fuelSlip.Parameters,
            fuelSlip.Summary,
            null,
            fuelSlip.Row);
    }

    public async Task<ReportPrintResponseDto> BuildPrintPayloadAsync(
        HttpContext context,
        ReportPrintRequestDto request,
        CancellationToken cancellationToken)
    {
        var (userId, isPrivileged) = await userContextService.ResolveUserAsync(context, cancellationToken);
        var (canonicalReport, canonicalDataSet) = ValidateReportAndDataSet(request.ReportName, request.DataSetName);

        if (canonicalReport == "Running_Chart.rdlc")
        {
            var loaded = await LoadRunningChartAsync(
                userId,
                isPrivileged,
                request.VehicleNo,
                request.FromDate,
                request.ToDate,
                request.Title,
                request.Search,
                cancellationToken);

            return new ReportPrintResponseDto(
                canonicalReport,
                canonicalDataSet,
                loaded.Parameters.Title,
                request.ZoomPercent,
                DefaultPrintSettings,
                loaded.Parameters,
                loaded.Summary,
                loaded.Rows,
                null);
        }

        var fuelSlip = await LoadFuelSlipAsync(userId, isPrivileged, request.RecId, request.Title, cancellationToken);
        return new ReportPrintResponseDto(
            canonicalReport,
            canonicalDataSet,
            fuelSlip.Parameters.Title,
            request.ZoomPercent,
            DefaultPrintSettings,
            fuelSlip.Parameters,
            fuelSlip.Summary,
            null,
            fuelSlip.Row);
    }

    public async Task<ReportKeepAliveResponseDto> KeepAliveAsync(
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var (userId, _) = await userContextService.ResolveUserAsync(context, cancellationToken);
        return new ReportKeepAliveResponseDto(
            Status: "Alive",
            UserId: userId,
            KeepAliveIntervalSeconds: KeepAliveIntervalSeconds,
            ServerTimeUtc: DateTime.UtcNow);
    }

    public async Task<RegionsListResponseDto> GetRegionsAsync(
        HttpContext context,
        CancellationToken cancellationToken)
    {
        var access = await userContextService.ResolveReportAccessAsync(context, cancellationToken);
        var allRegions = await reportRepository.GetRegionsAsync(cancellationToken);

        var visibleRegions = access.CanAccessAllRegions
            ? allRegions
            : allRegions
                .Where(r => access.AssignedRegions.Contains(r.Region, StringComparer.OrdinalIgnoreCase))
                .ToArray();

        return new RegionsListResponseDto(
            IsRegionLocked: !access.CanAccessAllRegions,
            AssignedRegions: access.AssignedRegions,
            Regions: visibleRegions);
    }

    public async Task<SummaryNotApprovedResponseDto> GetSummaryNotApprovedAsync(
        HttpContext context,
        int? year,
        int? month,
        string? region,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        RequestValidationHelper.ValidatePaging(page, pageSize);
        var loaded = await LoadSummaryNotApprovedAsync(context, year, month, region, cancellationToken);

        var pagedItems = loaded.Rows
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToArray();

        var paged = PagedResultDto<SummaryNotApprovedRowDto>.Create(
            pagedItems,
            page,
            pageSize,
            loaded.Rows.Count);

        return new SummaryNotApprovedResponseDto(
            loaded.Year,
            loaded.Month,
            loaded.Region,
            loaded.Title,
            $"{loaded.BaseFileName}.xlsx",
            paged);
    }

    public async Task<ReportExportBuilder.ExportedFile> ExportSummaryNotApprovedAsync(
        HttpContext context,
        int? year,
        int? month,
        string? region,
        CancellationToken cancellationToken)
    {
        var loaded = await LoadSummaryNotApprovedAsync(context, year, month, region, cancellationToken);
        return ReportExportBuilder.BuildSummaryNotApprovedExcel(
            sheetName: loaded.BaseFileName,
            title: loaded.Title,
            baseFileName: loaded.BaseFileName,
            rows: loaded.Rows);
    }

    private async Task<(int Year, int Month, string Region, string Title, string BaseFileName, IReadOnlyList<SummaryNotApprovedRowDto> Rows)> LoadSummaryNotApprovedAsync(
        HttpContext context,
        int? year,
        int? month,
        string? region,
        CancellationToken cancellationToken)
    {
        var access = await userContextService.ResolveReportAccessAsync(context, cancellationToken);

        var now = DateTime.Today;
        var defaultDate = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
        var resolvedYear = year ?? defaultDate.Year;
        var resolvedMonth = month ?? defaultDate.Month;

        if (resolvedYear < 2000 || resolvedYear > 2100)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Invalid Year",
                "Query parameter 'year' must be between 2000 and 2100.");
        }

        if (resolvedMonth < 1 || resolvedMonth > 12)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Invalid Month",
                "Query parameter 'month' must be between 1 and 12.");
        }

        var targetRegion = string.IsNullOrWhiteSpace(region)
            ? (!access.CanAccessAllRegions && access.AssignedRegions.Count > 0
                ? access.AssignedRegions[0]
                : throw new ApiException(StatusCodes.Status400BadRequest, "Validation Failed",
                    "Query parameter 'region' is required."))
            : region.Trim();

        var allRegions = await reportRepository.GetRegionsAsync(cancellationToken);
        var matchedRegion = allRegions.FirstOrDefault(r =>
            string.Equals(r.Region, targetRegion, StringComparison.OrdinalIgnoreCase));

        if (matchedRegion is null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Region Not Found",
                $"Region '{targetRegion}' was not found.");
        }

        if (!access.CanAccessAllRegions
            && !access.AssignedRegions.Contains(matchedRegion.Region, StringComparer.OrdinalIgnoreCase))
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Access Denied",
                $"You do not have permission to view Monthly Summary Not Approved reports for region '{matchedRegion.Region}'.");
        }

        if (string.IsNullOrWhiteSpace(matchedRegion.RegionHeadServiceNo))
        {
            throw new ApiException(StatusCodes.Status422UnprocessableEntity, "Region Head Missing",
                $"Region '{matchedRegion.Region}' does not have a region head service number configured.");
        }

        var rows = await reportRepository.GetSummaryNotApprovedAsync(
            resolvedYear,
            resolvedMonth,
            matchedRegion.RegionHeadServiceNo,
            cancellationToken);

        var title = $"Monthly Summary Not Approved List for - {matchedRegion.Region} - {resolvedYear}/{resolvedMonth:D2}";
        var baseFileName = $"MONSUM_NT_APRVD_{matchedRegion.Region}_{resolvedYear}{resolvedMonth:D2}";

        return (resolvedYear, resolvedMonth, matchedRegion.Region, title, baseFileName, rows);
    }

    private async Task<(IReadOnlyList<RunningChartReportRowDto> Rows, ReportParametersDto Parameters, ReportSummaryDto Summary)> LoadRunningChartAsync(
        string userId,
        bool isPrivileged,
        string? vehicleNo,
        string? fromDateText,
        string? toDateText,
        string? title,
        string? search,
        CancellationToken cancellationToken)
    {
        var normalizedVehicleNo = RequestValidationHelper.NormalizeVehicleNo(vehicleNo);
        var fromDate = RequestValidationHelper.ParseIsoDate(fromDateText, "fromDate");
        var toDate = RequestValidationHelper.ParseIsoDate(toDateText, "toDate");

        var loaded = await LoadRunningChartByDatesAsync(
            userId,
            isPrivileged,
            normalizedVehicleNo,
            fromDate,
            toDate,
            title,
            search,
            cancellationToken);

        return (loaded.Rows, loaded.Parameters, loaded.Summary);
    }

    private async Task<(VehicleDetailsDto Vehicle, IReadOnlyList<RunningChartReportRowDto> Rows, ReportParametersDto Parameters, ReportSummaryDto Summary)> LoadRunningChartByDatesAsync(
        string userId,
        bool isPrivileged,
        string normalizedVehicleNo,
        DateTime fromDate,
        DateTime toDate,
        string? title,
        string? search,
        CancellationToken cancellationToken)
    {
        if (toDate < fromDate)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Invalid Date Range",
                "'toDate' cannot be earlier than 'fromDate'.");
        }

        if (fromDate.Year != toDate.Year || fromDate.Month != toDate.Month)
        {
            throw new ApiException(StatusCodes.Status422UnprocessableEntity, "Invalid Date Range",
                "Please select a date range within the same month.");
        }

        var (exists, hasAccess, _, details) = await vehicleRepository.GetVehicleAccessAndDetailsAsync(
            normalizedVehicleNo,
            userId,
            isPrivileged,
            cancellationToken);

        if (!exists)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Vehicle Not Found",
                $"Active allocated vehicle '{normalizedVehicleNo}' was not found.");
        }

        if (!hasAccess || details is null)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Access Denied",
                $"You do not have permission to view reports for vehicle '{normalizedVehicleNo}'.");
        }

        var (rows, totalMileageKm, totalDuration) = await reportRepository.GetRunningChartDataAsync(
            details.VehicleNo,
            fromDate,
            toDate,
            search,
            cancellationToken);

        var resolvedTitle = string.IsNullOrWhiteSpace(title)
            ? $"Running Chart for {fromDate:dd/MM/yyyy} To {toDate:dd/MM/yyyy}"
            : ValidateTitle(title);

        var parameters = new ReportParametersDto(
            resolvedTitle,
            details.CostCentreName ?? details.CostCentre ?? "SLT",
            details.VehicleNo,
            fromDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            toDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

        var summary = new ReportSummaryDto(
            TotalRecords: rows.Count,
            TotalMileageKm: totalMileageKm,
            TotalDrivingDuration: totalDuration,
            MatchedRecords: rows.Count);

        return (details, rows, parameters, summary);
    }

    private static DateTime ParseFlexibleReportDate(string? dateText, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(dateText) || !DateTime.TryParseExact(
            dateText.Trim(),
            ["yyyy-MM-dd", "dd/MM/yyyy"],
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var parsed))
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Invalid Date",
                $"Parameter '{parameterName}' must be in yyyy-MM-dd or dd/MM/yyyy format (e.g., 2026-12-01 or 01/12/2026).");
        }

        return parsed.Date;
    }

    private async Task<(FuelSlipReportRowDto Row, ReportParametersDto Parameters, ReportSummaryDto Summary)> LoadFuelSlipAsync(
        string userId,
        bool isPrivileged,
        long? recId,
        string? title,
        CancellationToken cancellationToken)
    {
        if (!recId.HasValue || recId.Value < 1)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Validation Failed",
                "Query parameter 'recId' must be a positive integer for FuelSlip.rdlc.");
        }

        var row = await reportRepository.GetFuelSlipAsync(recId.Value, cancellationToken);
        if (row is null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Fuel Slip Not Found",
                $"No manual fuel filling record was found for recId '{recId.Value}'.");
        }

        var (exists, hasAccess, _, details) = await vehicleRepository.GetVehicleAccessAndDetailsAsync(
            row.VehicleNo,
            userId,
            isPrivileged,
            cancellationToken);

        if (exists && !hasAccess)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Access Denied",
                $"You do not have permission to view fuel slip reports for vehicle '{row.VehicleNo}'.");
        }

        if (!exists && !isPrivileged)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Access Denied",
                $"You do not have permission to view fuel slip reports for vehicle '{row.VehicleNo}'.");
        }

        var resolvedTitle = string.IsNullOrWhiteSpace(title)
            ? $"Manual Fuel Filling Slip - Ref {row.RefNo}"
            : ValidateTitle(title);

        var parameters = new ReportParametersDto(
            resolvedTitle,
            details?.CostCentreName ?? details?.CostCentre ?? "SLT",
            row.VehicleNo,
            row.PumpedOn,
            row.PumpedOn);

        var summary = new ReportSummaryDto(1, 0m, null, 1);
        return (row, parameters, summary);
    }

    private static (string ReportName, string DataSetName) ValidateReportAndDataSet(string? reportName, string? dataSetName)
    {
        if (string.IsNullOrWhiteSpace(reportName))
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Validation Failed",
                "Query parameter 'reportName' is required (supported: Running_Chart.rdlc, FuelSlip.rdlc).");
        }

        var trimmedReport = reportName.Trim();
        var match = ReportToDefaultDataSet.FirstOrDefault(kvp =>
            string.Equals(kvp.Key, trimmedReport, StringComparison.OrdinalIgnoreCase));

        if (string.IsNullOrEmpty(match.Key))
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Unsupported Report",
                $"Report '{trimmedReport}' is not supported. Supported reports: Running_Chart.rdlc, FuelSlip.rdlc.");
        }

        var expectedDataSet = match.Value;
        if (!string.IsNullOrWhiteSpace(dataSetName)
            && !string.Equals(dataSetName.Trim(), expectedDataSet, StringComparison.OrdinalIgnoreCase))
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Dataset Mismatch",
                $"DataSetName '{dataSetName.Trim()}' does not match '{match.Key}'. Expected '{expectedDataSet}'.");
        }

        return (match.Key, expectedDataSet);
    }

    private static string NormalizeExportFormat(string? format)
    {
        if (string.IsNullOrWhiteSpace(format))
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Validation Failed",
                "Query parameter 'format' is required (supported: EXCELOPENXML, PDF, WORDOPENXML).");
        }

        return format.Trim().ToUpperInvariant() switch
        {
            "EXCELOPENXML" or "EXCEL" or "XLSX" => "EXCELOPENXML",
            "PDF" => "PDF",
            "WORDOPENXML" or "WORD" or "DOCX" => "WORDOPENXML",
            _ => throw new ApiException(StatusCodes.Status400BadRequest, "Unsupported Export Format",
                $"Export format '{format.Trim()}' is not supported. Allowed formats: EXCELOPENXML, PDF, WORDOPENXML.")
        };
    }

    private static string ValidateTitle(string title)
    {
        var trimmed = title.Trim();
        if (trimmed.Length > 200)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Validation Failed",
                "Parameter 'title' cannot exceed 200 characters.");
        }
        return trimmed;
    }

    private static string GetDefaultTitle(string reportName) =>
        reportName == "FuelSlip.rdlc" ? "Manual Fuel Filling Slip" : "Running Chart";

    private static string SanitizeFileName(string? requestedName, string fallback)
    {
        if (string.IsNullOrWhiteSpace(requestedName))
        {
            return fallback;
        }

        var withoutExtension = Path.GetFileNameWithoutExtension(requestedName.Trim());
        var cleaned = UnsafeFileNamePattern().Replace(withoutExtension, "_").Trim('_');
        return string.IsNullOrWhiteSpace(cleaned) ? fallback : cleaned;
    }
}
