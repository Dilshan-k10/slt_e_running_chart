using System.ComponentModel.DataAnnotations;

namespace ERunningChart.Api.DTOs;

public sealed record ManualTripVehicleDto(
    string VehicleNo,
    string VehicleType,
    string VehicleDescription);

public sealed record ManualTripRecordDto(
    string VehicleNo,
    DateTime EventDate,
    decimal Mileage,
    string EntryType);

public sealed record ManualTripDetailsDto(
    string? StartLocation,
    string? TripInfo,
    string? Purpose);

public sealed record ManualTripSearchResponseDto(
    string VehicleNo,
    IReadOnlyList<ManualTripRecordDto> Records,
    ManualTripDetailsDto? SelectedRecordDetails);

public sealed record ManualTripEntryFormDto(
    string VehicleNo,
    string VehicleType,
    DateTime? EventDate,
    IReadOnlyList<string> Purposes,
    decimal MinimumMileage,
    decimal MaximumMileage,
    bool IsDriverRequired);

/// <summary>Request payload for saving a manual trip entry.</summary>
public sealed record CreateManualTripEntryRequestDto
{
    [Required]
    [StringLength(50)]
    public string VehicleNo { get; init; } = string.Empty;

    [Required]
    public DateOnly? EventDate { get; init; }

    [Range(typeof(decimal), "1", "9999.999")]
    public decimal Mileage { get; init; }

    [Required]
    [StringLength(200)]
    public string StartLocation { get; init; } = string.Empty;

    [Required]
    [StringLength(200)]
    [RegularExpression(@"^[a-zA-Z0-9-, ]+$")]
    public string TripInfo { get; init; } = string.Empty;

    [StringLength(6)]
    public string? DriverServiceNo { get; init; }

    public string? DriverName { get; init; }

    [StringLength(100)]
    public string? Remarks { get; init; }

    public string? Purpose { get; init; }
}

/// <summary>Saved manual trip entry and its trip details.</summary>
public sealed record ManualTripEntryResponseDto(
    ManualTripRecordDto Record,
    ManualTripDetailsDto? Details);

public sealed class ManualTripVehicleRequestDto
{
    [Required]
    [StringLength(50)]
    public string VehicleNo { get; init; } = string.Empty;
}

public sealed class ManualTripEntryFormRequestDto
{
    [Required]
    [StringLength(50)]
    public string VehicleNo { get; init; } = string.Empty;

    public DateTime? EventDate { get; init; }
}
