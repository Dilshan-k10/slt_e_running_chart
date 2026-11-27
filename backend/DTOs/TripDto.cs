namespace ERunningChart.Api.DTOs;

public record TripDto(int OrderNo, string? StartTime, string? StartLocation, string? EndTime,
    string? EndLocation, decimal Mileage, string? DrivingDuration, string? ApprovalStatus,
    string? Purpose, string? Comments);

public record TripDayDto(string? DriverServiceNo, string? DriverName, bool MonthlySummaryApproved, List<TripDto> Trips);
