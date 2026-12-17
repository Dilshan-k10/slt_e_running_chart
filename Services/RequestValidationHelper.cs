using System.Globalization;
using slt_e_running_chart.Models;

namespace slt_e_running_chart.Services;

/// <summary>
/// Shared validation helpers for services.
/// </summary>
public static class RequestValidationHelper
{
    public const int MaxPageSize = 100;

    public static void ValidatePaging(int page, int pageSize)
    {
        if (page < 1)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Invalid Pagination",
                "Query parameter 'page' must be at least 1.");
        }

        if (pageSize < 1 || pageSize > MaxPageSize)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Invalid Pagination",
                $"Query parameter 'pageSize' must be between 1 and {MaxPageSize}.");
        }
    }

    public static string NormalizeVehicleNo(string? vehicleNo)
    {
        if (string.IsNullOrWhiteSpace(vehicleNo))
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Validation Failed",
                "Vehicle number is required.");
        }

        var trimmed = vehicleNo.Trim();
        if (trimmed.Length > 20)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Validation Failed",
                "Vehicle number cannot exceed 20 characters.");
        }

        return trimmed;
    }

    public static DateTime ParseIsoDate(string? dateText, string parameterName = "date")
    {
        if (string.IsNullOrWhiteSpace(dateText) || !DateTime.TryParseExact(
            dateText.Trim(),
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var parsed))
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Invalid Date",
                $"Parameter '{parameterName}' must be in yyyy-MM-dd format (e.g., 2024-12-20).");
        }

        return parsed.Date;
    }

    public static DateTime? ParseOptionalIsoMonth(string? monthText)
    {
        if (string.IsNullOrWhiteSpace(monthText))
        {
            return null;
        }

        if (!DateTime.TryParseExact(
            monthText.Trim(),
            "yyyy-MM",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var parsed))
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Invalid Month",
                "Query parameter 'month' must be in yyyy-MM format (e.g., 2024-12).");
        }

        return new DateTime(parsed.Year, parsed.Month, 1);
    }
}
