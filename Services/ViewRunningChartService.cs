
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Models;
using slt_e_running_chart.Repositories;

namespace slt_e_running_chart.Services;

/// <summary>
/// Validates Running Chart requests and retrieves report data.
/// </summary>
public sealed class RunningChartService(
    RunningChartRepository runningChartRepository)
{
    public async Task<RunningChartResponseDto> GetRunningChartAsync(
        string? vehicleNo,
        string? from,
        string? to,
        CancellationToken cancellationToken)
    {
        var normalizedVehicleNo =
            RequestValidationHelper.NormalizeVehicleNo(vehicleNo);

        var fromDate =
            RequestValidationHelper.ParseIsoDate(from, "from");

        var toDate =
            RequestValidationHelper.ParseIsoDate(to, "to");

        if (toDate < fromDate)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Invalid Date Range",
                "The 'to' date cannot be earlier than the 'from' date.");
        }

        // Legacy Running Chart allows dates within the same month.
        if (fromDate.Year != toDate.Year ||
            fromDate.Month != toDate.Month)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Invalid Date Range",
                "The 'from' and 'to' dates must be within the same month.");
        }

        return await runningChartRepository.GetRunningChartAsync(
            normalizedVehicleNo,
            fromDate,
            toDate,
            cancellationToken);
    }
}
