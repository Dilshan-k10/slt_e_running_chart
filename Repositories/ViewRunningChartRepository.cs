
using slt_e_running_chart.DTOs;

namespace slt_e_running_chart.Repositories;

/// <summary>
/// Provides Running Chart report data.
/// Currently uses mock data until the Oracle database is hosted.
/// </summary>
public sealed class RunningChartRepository
{
    public Task<RunningChartResponseDto> GetRunningChartAsync(
        string vehicleNo,
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // TEMPORARY MOCK DATA.
        // Replace this with the Oracle query after database hosting.
        var allTrips = new List<RunningChartTripDto>
        {
            new(
                "226-3166",
                "2026-12-01",
                "08:00",
                "09:15",
                "Colombo",
                "Gampaha",
                35.50m,
                "01:15",
                1,
                "019781",
                "OFFICIAL",
                "Sample mock trip",
                "Sample Driver"),

            new(
                "226-3166",
                "2026-12-02",
                "09:00",
                "10:30",
                "Gampaha",
                "Colombo",
                32.75m,
                "01:30",
                1,
                "019781",
                "OFFICIAL",
                "Sample mock trip",
                "Sample Driver")
        };

        var trips = allTrips
            .Where(t =>
                string.Equals(t.VehicleNo, vehicleNo, StringComparison.OrdinalIgnoreCase)
                && DateTime.Parse(t.EventDate) >= fromDate
                && DateTime.Parse(t.EventDate) <= toDate)
            .ToList();

        var response = new RunningChartResponseDto(
            vehicleNo,
            fromDate.ToString("yyyy-MM-dd"),
            toDate.ToString("yyyy-MM-dd"),
            "Sample Office",
            trips,
            trips.Sum(t => t.MileageKm));

        return Task.FromResult(response);
    }
}
