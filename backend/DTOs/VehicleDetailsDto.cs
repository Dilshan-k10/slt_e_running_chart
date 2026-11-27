namespace ERunningChart.Api.DTOs;

public record VehicleDetailsDto(string VehicleNo, string? VehicleType, string? CostCentre,
    string? CostCentreName, string? Category, string? Owner, DateTime? AllocationDate);
