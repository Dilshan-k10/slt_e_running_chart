using ERunningChart.Api.DTOs;

namespace ERunningChart.Api.Services;

public interface IHealthService
{
    HealthResponseDto GetStatus();
}
