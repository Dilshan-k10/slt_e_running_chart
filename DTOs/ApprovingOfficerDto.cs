namespace slt_e_running_chart.DTOs;

public record ApprovingOfficerDto(string VehicleNo, string? DailyOfficerServiceNo, string? DailyOfficerName,
    string? MonthlyOfficerServiceNo, string? MonthlyOfficerName, string? ExecutiveOfficerServiceNo, string? ExecutiveOfficerName);
