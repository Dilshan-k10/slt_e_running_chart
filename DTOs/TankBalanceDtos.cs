using System.ComponentModel.DataAnnotations;

namespace slt_e_running_chart.DTOs;

/// <summary>A vehicle the current user can select for tank-balance maintenance.</summary>
public sealed record TankBalanceVehicleDto(string VehicleNo, string VehicleType, string VehicleDescription);

/// <summary>Tank balance and fuel-consumption information for a vehicle.</summary>
public sealed record TankBalanceResponseDto(
    string VehicleNo,
    string VehicleType,
    DateTimeOffset? AsAtDate,
    decimal? BalanceLiters,
    decimal? FuelConsumptionRate,
    string? UpdatedBy,
    DateTimeOffset? UpdatedOn);

/// <summary>Values to create or update for a vehicle's tank balance.</summary>
public sealed record UpdateTankBalanceRequestDto
{
    [Required]
    public DateTimeOffset? AsAtDate { get; init; }

    [Required]
    [Range(typeof(decimal), "0.01", "999.99")]
    public decimal? BalanceLiters { get; init; }

    [Required]
    [Range(typeof(decimal), "1", "100")]
    public decimal? FuelConsumptionRate { get; init; }
}
