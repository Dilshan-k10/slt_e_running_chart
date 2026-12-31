using System.ComponentModel.DataAnnotations;

namespace slt_e_running_chart.DTOs;

public record MonthlySummaryDto(string VehicleNo, decimal? ApprovedKmRun, int SummaryYear, int SummaryMonth,
    string? ApprovedBy, DateTime? ApprovedOn, string? YearMonth, bool ShowRemoveButton);

public record MonthlySummarySearchResponse(bool ShowRemoveAllButton, IReadOnlyList<MonthlySummaryDto> Summaries);

public class MonthlySummaryRemovalSearchRequest
{
    [Required, StringLength(20, MinimumLength = 1)]
    public string VehicleNo { get; set; } = string.Empty;
}
