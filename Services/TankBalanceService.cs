using slt_e_running_chart.DTOs;
using slt_e_running_chart.Repositories;

namespace slt_e_running_chart.Services;

public sealed class TankBalanceService(TankBalanceRepository repository) : ITankBalanceService
{
    public Task<IReadOnlyList<TankBalanceVehicleDto>> GetEligibleVehiclesAsync(
        string userId,
        string groupId,
        CancellationToken cancellationToken) =>
        repository.GetEligibleVehiclesAsync(userId, groupId, cancellationToken);

    public Task<TankBalanceResponseDto?> GetTankBalanceAsync(
        string vehicleNo,
        string userId,
        string groupId,
        CancellationToken cancellationToken) =>
        repository.GetTankBalanceAsync(vehicleNo, userId, groupId, cancellationToken);

    public Task<TankBalanceSaveStatus> SaveTankBalanceAsync(
        string vehicleNo,
        string userId,
        string updatedBy,
        string groupId,
        UpdateTankBalanceRequestDto request,
        CancellationToken cancellationToken) =>
        repository.SaveTankBalanceAsync(
            vehicleNo,
            userId,
            updatedBy,
            groupId,
            request,
            cancellationToken);
}
