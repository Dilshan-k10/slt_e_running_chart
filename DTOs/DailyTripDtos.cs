using System.ComponentModel.DataAnnotations;

namespace slt_e_running_chart.DTOs;

/// <summary>
/// Daily mileage summary row displayed in the Approve Daily Trips search grid.
/// </summary>
public sealed record DailyMileageSummaryDto(
    string VehicleNo,
    string EventDate,
    string DayOfWeek,
    string? DrivingDuration,
    decimal MileageKm,
    string ApprovalStatus,
    string? ApprovedBy,
    string? ApprovedOn,
    string? DriverServiceNo,
    string? DriverName,
    string? Remarks,
    string? EntryType,
    bool Locked,
    bool CanRemove);

/// <summary>
/// Combined vehicle metadata and paginated daily mileage grid returned on Search.
/// </summary>
public sealed record DailyMileageSearchResponseDto(
    VehicleDetailsDto Vehicle,
    PagedResultDto<DailyMileageSummaryDto> DailyMileages);

/// <summary>
/// Individual trip record displayed on the Trip Info &amp; Approval page.
/// </summary>
public sealed record TripInfoDto(
    int TripId,
    string? StartTime,
    string? StartLocation,
    string? StartLatitude,
    string? StartLongitude,
    string? EndTime,
    string? EndLocation,
    string? EndLatitude,
    string? EndLongitude,
    decimal MileageKm,
    string? DrivingDuration,
    string ApprovalStatus,
    string? Purpose,
    string? Comments,
    bool OutOfHours);

/// <summary>
/// Full trip information payload for a specific vehicle and date.
/// </summary>
public sealed record DayTripsResponseDto(
    DailyMileageSummaryDto Summary,
    string? VehicleType,
    string OwnershipType,
    bool DriverRequired,
    bool HasTripInfo,
    IReadOnlyList<TripInfoDto> Trips);

/// <summary>
/// Trip purpose lookup option from MONICA.RUN_TRIP_PURPOSE.
/// </summary>
public sealed record TripPurposeDto(
    string Id,
    string Label,
    int Order,
    bool RequiresComment);

/// <summary>
/// Driver lookup response returned by the driver check endpoint.
/// </summary>
public sealed record DriverLookupDto(
    string ServiceNo,
    string? DriverName,
    string? Status,
    bool ManualNameAllowed);

/// <summary>
/// Approval decision for a single trip row.
/// </summary>
public sealed class TripApprovalItemRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "TripId must be a positive integer.")]
    public int TripId { get; set; }

    public bool Approved { get; set; }

    [StringLength(50, ErrorMessage = "Purpose cannot exceed 50 characters.")]
    public string? Purpose { get; set; }

    [StringLength(100, ErrorMessage = "Comments cannot exceed 100 characters.")]
    public string? Comments { get; set; }
}

/// <summary>
/// Request payload for APPROVE &amp; SAVE CHANGES on a day's trips.
/// </summary>
public sealed class ApproveDailyTripsRequestDto
{
    [StringLength(20, ErrorMessage = "Driver service number cannot exceed 20 characters.")]
    public string? DriverServiceNo { get; set; }

    [StringLength(50, ErrorMessage = "Driver name cannot exceed 50 characters.")]
    public string? DriverName { get; set; }

    [Required(ErrorMessage = "Trips list is required.")]
    [MinLength(1, ErrorMessage = "At least one trip decision must be submitted.")]
    public List<TripApprovalItemRequestDto> Trips { get; set; } = [];
}

/// <summary>
/// Request payload for DISAPPROVE ALL on a day's trips.
/// </summary>
public sealed class DisapproveAllTripsRequestDto
{
    [StringLength(20, ErrorMessage = "Driver service number cannot exceed 20 characters.")]
    public string? DriverServiceNo { get; set; }

    [StringLength(50, ErrorMessage = "Driver name cannot exceed 50 characters.")]
    public string? DriverName { get; set; }

    [StringLength(100, ErrorMessage = "Remarks cannot exceed 100 characters.")]
    public string? Remarks { get; set; }
}

/// <summary>
/// Request payload for removing a day's unapproved mileage and trip details.
/// </summary>
public sealed class RemoveTripRequestDto
{
    [Required(ErrorMessage = "Removal reason is required.")]
    [StringLength(100, ErrorMessage = "Removal reason cannot exceed 100 characters.")]
    public string Reason { get; set; } = string.Empty;
}

/// <summary>
/// Confirmation response returned after archiving and removing a day's trip details.
/// </summary>
public sealed record RemoveTripResponseDto(
    string VehicleNo,
    string EventDate,
    int ArchivedMileageCount,
    int ArchivedTripCount,
    string DeletedBy,
    string DeletedOn,
    string Reason,
    string Message);
