namespace slt_e_running_chart.DTOs;

public sealed record RunningChartTripDto(
    string VehicleNo,
    string EventDate,
    string StartTime,
    string EndTime,
    string StartLocation,
    string EndLocation,
    decimal MileageKm,
    string DrivingDuration,
    int OrderNo,
    string? ApprovedBy,
    string? Purpose,
    string? Comments,
    string? DriverName
);

public sealed record RunningChartResponseDto(
    string VehicleNo,
    string FromDate,
    string ToDate,
    string Office,
    IReadOnlyList<RunningChartTripDto> Trips,
    decimal TotalMileage
);

public sealed record RunningChartVehicleDto(
    string VehicleNo,
    string OwnershipType,
    string DisplayText
);

public sealed record ViewRunningChartFiltersResponseDto(
    string LoggedInUser,
    string? SelectedVehicleNo,
    string FromDate,
    string ToDate,
    IReadOnlyList<RunningChartVehicleDto> Vehicles
);

public sealed record GenerateRunningChartRequestDto(
    string? VehicleNo,
    string? From,
    string? To
);

public sealed record GenerateRunningChartResponseDto(
    bool Success,
    string Message,
    string VehicleNo,
    string FromDate,
    string ToDate,
    string ReportName,
    string DataSetName,
    string Title,
    string ReportViewerUrl,
    string WindowTarget,
    string WindowFeatures
);