using slt_e_running_chart.DTOs;
using slt_e_running_chart.Models;
using slt_e_running_chart.Repositories;

namespace slt_e_running_chart.Services;

/// <summary>
/// Provides reusable vehicle catalog queries and user-assigned vehicle lookups with validation.
/// </summary>
public sealed class VehicleService(
    VehicleRepository vehicleRepository,
    UserContextService userContextService)
{
    public async Task<PagedResultDto<VehicleSummaryDto>> GetAllVehiclesAsync(
        HttpContext context,
        string? search,
        string? vehicleType,
        string? category,
        string? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        await userContextService.ResolveUserAsync(context, cancellationToken);
        RequestValidationHelper.ValidatePaging(page, pageSize);
        return await vehicleRepository.GetAllVehiclesAsync(search, vehicleType, category, status, page, pageSize, cancellationToken);
    }

    public async Task<PagedResultDto<AssignedVehicleDto>> GetAssignedVehiclesAsync(
        HttpContext context,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        RequestValidationHelper.ValidatePaging(page, pageSize);
        var (userId, isPrivileged) = await userContextService.ResolveUserAsync(context, cancellationToken);
        return await vehicleRepository.GetAssignedVehiclesAsync(userId, isPrivileged, search, page, pageSize, cancellationToken);
    }

    public async Task<VehicleDetailsDto> GetVehicleDetailsAsync(
        HttpContext context,
        string vehicleNo,
        CancellationToken cancellationToken)
    {
        var normalizedVehicleNo = RequestValidationHelper.NormalizeVehicleNo(vehicleNo);
        var (userId, isPrivileged) = await userContextService.ResolveUserAsync(context, cancellationToken);

        var (exists, hasAccess, _, details) = await vehicleRepository.GetVehicleAccessAndDetailsAsync(
            normalizedVehicleNo,
            userId,
            isPrivileged,
            cancellationToken);

        if (!exists)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Vehicle Not Found",
                $"Active allocated vehicle '{normalizedVehicleNo}' was not found.");
        }

        if (!hasAccess || details is null)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Access Denied",
                $"You do not have permission to view vehicle '{normalizedVehicleNo}'.");
        }

        return details;
    }
}
