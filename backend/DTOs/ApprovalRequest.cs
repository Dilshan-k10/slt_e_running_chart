using System.ComponentModel.DataAnnotations;

namespace ERunningChart.Api.DTOs;

public record TripApprovalDto(int OrderNo, bool Approved, string? Purpose, string? Comments);

public class ApprovalRequest
{
    public string? DriverServiceNo { get; set; }
    public string? DriverName { get; set; }
    [Required, MinLength(1)]
    public List<TripApprovalDto> Trips { get; set; } = [];
}

public class DisapproveAllRequest
{
    public string? DriverServiceNo { get; set; }
    public string? DriverName { get; set; }
}
