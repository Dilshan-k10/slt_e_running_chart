
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Models;
using slt_e_running_chart.Repositories;

namespace slt_e_running_chart.Services;

public sealed class GenerateRunningChartService
{
    private readonly GenerateRunningChartRepository _repository;

    public GenerateRunningChartService(
        GenerateRunningChartRepository repository)
    {
        _repository = repository;
    }

    public async Task<GenerateRunningChartResponseDto> GenerateReportAsync(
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

        if (fromDate.Year != toDate.Year ||
            fromDate.Month != toDate.Month)
        {
            throw new ApiException(
                StatusCodes.Status400BadRequest,
                "Invalid Date Range",
                "The 'from' and 'to' dates must be within the same month.");
        }

        return await _repository.GenerateReportAsync(
            normalizedVehicleNo,
            fromDate,
            toDate,
            cancellationToken);
    }
}
