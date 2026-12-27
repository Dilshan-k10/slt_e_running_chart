using slt_e_running_chart.DTOs;
using slt_e_running_chart.Repositories;

namespace slt_e_running_chart.Services;

public sealed class ViewRunningChartFiltersService(
    ViewRunningChartFiltersRepository filtersRepository)
{
    public async Task<ViewRunningChartFiltersResponseDto> GetFiltersAsync(
        string loggedInUser,
        CancellationToken cancellationToken)
    {
        var vehicles = await filtersRepository.GetVehiclesAsync(
            loggedInUser,
            cancellationToken);

        return new ViewRunningChartFiltersResponseDto(
            loggedInUser,
            null,
            "2026-12-01",
            "2026-12-07",
            vehicles);
    }
}