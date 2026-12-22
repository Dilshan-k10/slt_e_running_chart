using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Repositories;

public sealed class ViewRunningChartFiltersRepository
{
    public Task<IReadOnlyList<RunningChartVehicleDto>> GetVehiclesAsync(
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<RunningChartVehicleDto> vehicles =
        [
            new("20-3813", "HIRED", "20-3813 - HIRED"),
            new("226-3099", "OWNED", "226-3099 - OWNED"),
            new("226-3166", "OWNED", "226-3166 - OWNED"),
            new("WPCAC-2177", "LEASED", "WPCAC-2177 - LEASED"),
            new("WPZA-7239", "OWNED", "WPZA-7239 - OWNED")
        ];

        return Task.FromResult(vehicles);
    }
}