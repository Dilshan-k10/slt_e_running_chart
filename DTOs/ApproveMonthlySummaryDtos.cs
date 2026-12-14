namespace slt_e_running_chart.DTOs;

public record CurrentUserDto(
    string UserId,
    string GroupId,
    string? Region);

public record MonthlySummaryItemDto(
    string VehicleNo,
    string? VehicleType,
    int Year,
    int Month,
    string YearMon,
    decimal? ApprovedKmRun,
    decimal? NotApprovedKmRun,
    decimal? ActualKmRun,
    decimal? TotalFuelPumps,
    decimal? TankBalanceBom,
    decimal? TotalFuelConsumed,
    decimal? TankBalanceEom,
    decimal? Kmpl,
    string? Status,
    bool IsApproved,
    string? Remarks,
    string? ApprovedBy,
    DateTime? ApprovedOn);

public record MonthlySummaryResponseDto(
    int Year,
    int Month,
    string BannerMessage,
    List<MonthlySummaryItemDto> Items);

public record MonthlySummaryApprovalDecisionDto(
    string VehicleNo,
    bool Approved,
    string? Remarks = null,
    decimal? ActualKmRun = null);

public record SaveMonthlySummaryApprovalRequest(
    int Year,
    int Month,
    List<MonthlySummaryApprovalDecisionDto> Decisions);

public record MonthlySummaryHistoryDto(
    int Year,
    int Month,
    string YearMon,
    int TotalRecords,
    int ApprovedCount,
    decimal TotalApprovedKmRun,
    decimal TotalFuelConsumed,
    DateTime? LastApprovedOn,
    string? LastApprovedBy);