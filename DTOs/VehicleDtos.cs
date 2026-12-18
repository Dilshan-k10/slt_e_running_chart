namespace slt_e_running_chart.DTOs;

/// <summary>
/// Reusable vehicle summary returned by the general Get All Vehicles endpoint.
/// </summary>
public sealed record VehicleSummaryDto(
    string VehicleNo,
    string? VehicleType,
    string OwnershipType,
    string? Category,
    string? CategoryTransport,
    string? FuelType,
    string? Status);

/// <summary>
/// Vehicle assigned to the logged-in user for the Approve Daily Trips selector.
/// </summary>
public sealed record AssignedVehicleDto(
    string VehicleNo,
    string? VehicleType,
    string OwnershipType,
    string DisplayLabel,
    string? Category,
    string? CostCentre,
    bool CanApprove,
    IReadOnlyList<string> RolesForVehicle);

/// <summary>
/// Vehicle allocation and cost centre metadata displayed on the Daily Mileages search view.
/// </summary>
public sealed record VehicleDetailsDto(
    string VehicleNo,
    string? VehicleType,
    string OwnershipType,
    string? CostCentre,
    string? CostCentreName,
    string? Category,
    string? Owner,
    string? AllocationDate,
    string? ExecutiveOfficerServiceNo,
    bool CanApprove,
    bool IsExecutiveOfficer);
