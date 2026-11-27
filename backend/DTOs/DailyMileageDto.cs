namespace ERunningChart.Api.DTOs;

public record DailyMileageDto(DateTime EventDate, string? DrivingDuration, decimal Mileage, string? ApprovalStatus);
