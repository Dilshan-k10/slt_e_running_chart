using System.ComponentModel.DataAnnotations;

namespace slt_e_running_chart.DTOs;

public class MonthlySummaryRemovalRequest
{
    [Required, StringLength(20)]
    public string VehicleNo { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Reason { get; set; } = string.Empty;
}
