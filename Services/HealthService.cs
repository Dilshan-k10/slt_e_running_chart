using ERunningChart.Api.DTOs;

namespace ERunningChart.Api.Services;

public sealed class HealthService
{
    public HealthResponseDto GetStatus() =>
        new("Healthy", "ERunningChart.Api");
}
