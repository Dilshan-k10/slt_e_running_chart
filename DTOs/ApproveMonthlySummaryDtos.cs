using System.ComponentModel.DataAnnotations;

namespace slt_e_running_chart.DTOs;

public record CurrentUserDto(
    string UserId,
    int? RoleId,
    string RoleName,
    string? Region,
    bool IsElevatedAccess = false);

public record ApproveMonthlySummarySearchRequest(
    [Range(2000, 2100)] int? Year,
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
    [Required] string VehicleNo,
    bool Approved,
    [Range(0, 99999.99)] decimal? ActualKmRun,
    string? Remarks);

public record SaveMonthlySummaryApprovalRequest(
    [Range(2000, 2100)] int Year,
    [Range(1, 12)] int Month,
    [Required, MinLength(1)] List<MonthlySummaryApprovalDecisionDto> Decisions);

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