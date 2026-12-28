using slt_e_running_chart.DTOs;
using slt_e_running_chart.Repositories;

namespace slt_e_running_chart.Services;

public interface ITankBalanceService
{
    Task<IReadOnlyList<TankBalanceVehicleDto>> GetEligibleVehiclesAsync(
        string userId,
        string groupId,
        CancellationToken cancellationToken);

    Task<TankBalanceResponseDto?> GetTankBalanceAsync(
        string vehicleNo,
        string userId,
        string groupId,
        CancellationToken cancellationToken);

    Task<TankBalanceSaveStatus> SaveTankBalanceAsync(
        string vehicleNo,
        string userId,
        string updatedBy,
        string groupId,
        UpdateTankBalanceRequestDto request,
        CancellationToken cancellationToken);
}
