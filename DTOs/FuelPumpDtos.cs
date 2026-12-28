namespace slt_e_running_chart.DTOs;

public record FuelPumpVehicleDto(string VehicleNo, string? VehicleType);

public record FuelPumpDto(
    long RecId, string VehicleNo, DateTime PumpedOn, decimal? PumpedLiters,
    decimal? PumpedValue, string? FuelType, string? FuelSupplier,
    string? InvoiceNo, string? InfoSource, string? UpdatedBy, DateTime? UpdatedOn);

public record FuelPumpPageDto(int Page, int PageSize, long TotalCount, IReadOnlyList<FuelPumpDto> Items);

public record FuelPumpEntryFormDto(string VehicleNo, DateOnly DefaultPumpedOn, IReadOnlyList<string> FuelTypes);
