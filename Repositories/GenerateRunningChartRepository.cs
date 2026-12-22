
using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Repositories;

public sealed class GenerateRunningChartRepository
{
    public Task<GenerateRunningChartResponseDto> GenerateReportAsync(
        string vehicleNo,
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        const string reportName = "Running_Chart.rdlc";
        const string dataSetName = "RPT_RUNNING_CHART";

        var fromText = fromDate.ToString("dd/MM/yyyy");
        var toText = toDate.ToString("dd/MM/yyyy");

        var title = $"Running Chart for {fromText} To {toText}";

        var reportViewerUrl =
            $"ReportViewer.aspx?ReportName={Uri.EscapeDataString(reportName)}" +
            $"&DataSetName={Uri.EscapeDataString(dataSetName)}" +
            $"&Title={Uri.EscapeDataString(title)}" +
            "&viewtype=";

        var windowFeatures =
            "scrollbars=yes,menubar=yes,titlebar=yes,resizable=yes";

        var response = new GenerateRunningChartResponseDto(
            true,
            "Running Chart report request prepared successfully.",
            vehicleNo,
            fromDate.ToString("yyyy-MM-dd"),
            toDate.ToString("yyyy-MM-dd"),
            reportName,
            dataSetName,
            title,
            reportViewerUrl,
            "_blank",
            windowFeatures
        );

        return Task.FromResult(response);
    }
}
