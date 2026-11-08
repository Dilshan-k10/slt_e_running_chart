using ERunningChart.Api.DTOs;

namespace ERunningChart.Api.Services;

public sealed class HealthService : IHealthService
{
    public HealthResponseDto GetStatus()
    {
        return new HealthResponseDto("Healthy", "ERunningChart.Api");
    }
}
