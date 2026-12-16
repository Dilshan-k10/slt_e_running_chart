namespace slt_e_running_chart.DTOs;

public record CurrentUserDto(
    string UserId,
    string GroupId,
    string? Region);

public record MonthlySummarySearchRequest(
    int? Year,
    string? Month,
    string? VehicleNo,
    string? Status);

public record MonthlySummaryItemDto(
    string VehicleNo,
    string? VehicleType,
    int SummaryYear,
    int SummaryMonth,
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
    decimal? ActualKmRun,
    string? Remarks);

public record SaveMonthlySummaryApprovalRequest(
    int Year,
    int Month,
    List<MonthlySummaryApprovalDecisionDto> Decisions);

public record MonthlySummaryHistoryDto(
    int SummaryYear,
    int SummaryMonth,
    string YearMon,
    int TotalRecords,
    int ApprovedCount,
    decimal TotalApprovedKmRun,
    decimal TotalFuelConsumed,
    DateTime? LastApprovedOn,
    string? LastApprovedBy);