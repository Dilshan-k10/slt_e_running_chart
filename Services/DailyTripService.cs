using System.Text.RegularExpressions;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Models;
using slt_e_running_chart.Repositories;

namespace slt_e_running_chart.Services;

/// <summary>
/// Coordinates daily mileage search, trip info retrieval, driver validation, removal, and trip approval updates.
/// </summary>
public sealed partial class DailyTripService(
    VehicleRepository vehicleRepository,
    DailyTripRepository dailyTripRepository,
    UserContextService userContextService)
{
    private static readonly HashSet<string> AllowedSortFields = new(StringComparer.OrdinalIgnoreCase)
    {
        "eventDate",
        "drivingDuration",
        "mileageKm",
        "approvalStatus"
    };

    private static readonly HashSet<string> AllowedSortDirections = new(StringComparer.OrdinalIgnoreCase)
    {
        "asc",
        "desc"
    };

    [GeneratedRegex("^TF[0-9]{4}$", RegexOptions.CultureInvariant)]
    private static partial Regex TemporaryDriverPattern();

    [GeneratedRegex("^[0-9]{5}$", RegexOptions.CultureInvariant)]
    private static partial Regex FiveDigitServiceNoPattern();

    public async Task<DailyMileageSearchResponseDto> SearchDailyMileagesAsync(
        HttpContext context,
        string? vehicleNo,
        string? month,
        string sortBy,
        string sortDir,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var normalizedVehicleNo = RequestValidationHelper.NormalizeVehicleNo(vehicleNo);
        RequestValidationHelper.ValidatePaging(page, pageSize);
        var monthStart = RequestValidationHelper.ParseOptionalIsoMonth(month);

        if (!AllowedSortFields.Contains(sortBy))
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Invalid Sort Field",
                "Query parameter 'sortBy' must be one of: eventDate, drivingDuration, mileageKm, approvalStatus.");
        }

        if (!AllowedSortDirections.Contains(sortDir))
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Invalid Sort Direction",
                "Query parameter 'sortDir' must be 'asc' or 'desc'.");
        }

        var (_, details) = await EnsureVehicleAccessAsync(context, normalizedVehicleNo, requireApprove: false, cancellationToken);
        var paged = await dailyTripRepository.SearchDailyMileagesAsync(
            details.VehicleNo,
            monthStart,
            sortBy,
            sortDir,
            page,
            pageSize,
            details.IsExecutiveOfficer,
            cancellationToken);

        return new DailyMileageSearchResponseDto(details, paged);
    }

    public async Task<DayTripsResponseDto> GetTripsForDayAsync(
        HttpContext context,
        string vehicleNo,
        string date,
        CancellationToken cancellationToken)
    {
        var normalizedVehicleNo = RequestValidationHelper.NormalizeVehicleNo(vehicleNo);
        var eventDate = RequestValidationHelper.ParseIsoDate(date, "date");
        var (_, details) = await EnsureVehicleAccessAsync(context, normalizedVehicleNo, requireApprove: false, cancellationToken);

        var dayTrips = await dailyTripRepository.GetTripsForDayAsync(
            details.VehicleNo,
            details.VehicleType,
            details.OwnershipType,
            eventDate,
            details.IsExecutiveOfficer,
            cancellationToken);

        if (dayTrips is null)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Trips Not Found",
                $"No daily mileage or trip records found for '{details.VehicleNo}' on {eventDate:yyyy-MM-dd}.");
        }

        return dayTrips;
    }

    public async Task<IReadOnlyList<TripPurposeDto>> GetTripPurposesAsync(
        HttpContext context,
        CancellationToken cancellationToken)
    {
        await userContextService.ResolveUserAsync(context, cancellationToken);
        return await dailyTripRepository.GetTripPurposesAsync(cancellationToken);
    }

    public async Task<DriverLookupDto> LookupDriverAsync(
        HttpContext context,
        string? serviceNo,
        CancellationToken cancellationToken)
    {
        await userContextService.ResolveUserAsync(context, cancellationToken);
        var normalized = NormalizeDriverServiceNo(serviceNo);
        var (name, status) = await dailyTripRepository.FindDriverAsync(normalized, cancellationToken);
        var manualNameAllowed = string.IsNullOrWhiteSpace(name) && TemporaryDriverPattern().IsMatch(normalized);

        if (string.IsNullOrWhiteSpace(name) && !manualNameAllowed)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Driver Not Found",
                $"No driver found with service number '{normalized}'.");
        }

        return new DriverLookupDto(normalized, name, status, manualNameAllowed);
    }

    public async Task<DailyMileageSummaryDto> ApproveDailyTripsAsync(
        HttpContext context,
        string vehicleNo,
        string date,
        ApproveDailyTripsRequestDto request,
        CancellationToken cancellationToken)
    {
        var normalizedVehicleNo = RequestValidationHelper.NormalizeVehicleNo(vehicleNo);
        var eventDate = RequestValidationHelper.ParseIsoDate(date, "date");
        var (userId, details) = await EnsureVehicleAccessAsync(context, normalizedVehicleNo, requireApprove: true, cancellationToken);

        var isHired = string.Equals(details.OwnershipType, "HIRED", StringComparison.OrdinalIgnoreCase);
        var (resolvedDriverNo, resolvedDriverName) = isHired
            ? (null, null)
            : await ResolveDriverForSubmissionAsync(
                request.DriverServiceNo,
                request.DriverName,
                requireIfProvided: true,
                cancellationToken);

        var purposes = await dailyTripRepository.GetTripPurposesAsync(cancellationToken);
        var validPurposes = new HashSet<string>(purposes.Select(p => p.Id), StringComparer.OrdinalIgnoreCase);

        return await dailyTripRepository.SaveApprovalAsync(
            details.VehicleNo,
            eventDate,
            userId,
            details.OwnershipType,
            details.IsExecutiveOfficer,
            request,
            null,
            resolvedDriverNo,
            resolvedDriverName,
            validPurposes,
            cancellationToken);
    }

    public async Task<DailyMileageSummaryDto> DisapproveAllTripsAsync(
        HttpContext context,
        string vehicleNo,
        string date,
        DisapproveAllTripsRequestDto request,
        CancellationToken cancellationToken)
    {
        var normalizedVehicleNo = RequestValidationHelper.NormalizeVehicleNo(vehicleNo);
        var eventDate = RequestValidationHelper.ParseIsoDate(date, "date");
        var (userId, details) = await EnsureVehicleAccessAsync(context, normalizedVehicleNo, requireApprove: true, cancellationToken);

        var (resolvedDriverNo, resolvedDriverName) = await ResolveDriverForSubmissionAsync(
            request.DriverServiceNo,
            request.DriverName,
            requireIfProvided: false,
            cancellationToken);

        return await dailyTripRepository.SaveApprovalAsync(
            details.VehicleNo,
            eventDate,
            userId,
            details.OwnershipType,
            details.IsExecutiveOfficer,
            null,
            request,
            resolvedDriverNo,
            resolvedDriverName,
            new HashSet<string>(StringComparer.OrdinalIgnoreCase),
            cancellationToken);
    }

    public async Task<RemoveTripResponseDto> RemoveDailyTripsAsync(
        HttpContext context,
        string vehicleNo,
        string date,
        RemoveTripRequestDto request,
        CancellationToken cancellationToken)
    {
        var normalizedVehicleNo = RequestValidationHelper.NormalizeVehicleNo(vehicleNo);
        var eventDate = RequestValidationHelper.ParseIsoDate(date, "date");
        var reason = request.Reason?.Trim() ?? string.Empty;

        if (reason.Length <= 5)
        {
            throw new ApiException(StatusCodes.Status422UnprocessableEntity, "Invalid Removal Reason",
                "Removal reason must contain more than 5 characters.");
        }

        if (reason.Length > 100)
        {
            throw new ApiException(StatusCodes.Status422UnprocessableEntity, "Invalid Removal Reason",
                "Removal reason cannot exceed 100 characters.");
        }

        var (userId, details) = await EnsureVehicleAccessAsync(context, normalizedVehicleNo, requireApprove: false, cancellationToken);

        if (!details.IsExecutiveOfficer)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Removal Forbidden",
                $"Only the executive officer or an administrator can remove trip details for vehicle '{details.VehicleNo}'.");
        }

        return await dailyTripRepository.RemoveDailyTripsAsync(
            details.VehicleNo,
            eventDate,
            userId,
            reason,
            cancellationToken);
    }

    private async Task<(string UserId, VehicleDetailsDto Details)> EnsureVehicleAccessAsync(
        HttpContext context,
        string vehicleNo,
        bool requireApprove,
        CancellationToken cancellationToken)
    {
        var (userId, isPrivileged) = await userContextService.ResolveUserAsync(context, cancellationToken);
        var (exists, hasAccess, canApprove, details) = await vehicleRepository.GetVehicleAccessAndDetailsAsync(
            vehicleNo,
            userId,
            isPrivileged,
            cancellationToken);

        if (!exists)
        {
            throw new ApiException(StatusCodes.Status404NotFound, "Vehicle Not Found",
                $"Active allocated vehicle '{vehicleNo}' was not found.");
        }

        if (!hasAccess || details is null)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Access Denied",
                $"You do not have permission to access vehicle '{vehicleNo}'.");
        }

        if (requireApprove && !canApprove)
        {
            throw new ApiException(StatusCodes.Status403Forbidden, "Approval Forbidden",
                $"You are not authorized to approve or disapprove trips for vehicle '{vehicleNo}'.");
        }

        return (userId, details);
    }

    private async Task<(string? ServiceNo, string? Name)> ResolveDriverForSubmissionAsync(
        string? rawServiceNo,
        string? rawDriverName,
        bool requireIfProvided,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(rawServiceNo))
        {
            return (null, null);
        }

        var normalized = NormalizeDriverServiceNo(rawServiceNo);
        var (dbName, _) = await dailyTripRepository.FindDriverAsync(normalized, cancellationToken);

        if (!string.IsNullOrWhiteSpace(dbName))
        {
            return (normalized, dbName);
        }

        if (TemporaryDriverPattern().IsMatch(normalized) && !string.IsNullOrWhiteSpace(rawDriverName))
        {
            return (normalized, rawDriverName.Trim());
        }

        if (requireIfProvided)
        {
            throw new ApiException(StatusCodes.Status422UnprocessableEntity, "Invalid Driver",
                $"Driver service number '{normalized}' was not found.");
        }

        return (normalized, string.IsNullOrWhiteSpace(rawDriverName) ? null : rawDriverName.Trim());
    }

    private static string NormalizeDriverServiceNo(string? serviceNo)
    {
        if (string.IsNullOrWhiteSpace(serviceNo))
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Validation Failed",
                "Driver service number is required.");
        }

        var normalized = serviceNo.Trim().ToUpperInvariant();
        if (FiveDigitServiceNoPattern().IsMatch(normalized))
        {
            normalized = "0" + normalized;
        }

        if (normalized.Length > 10)
        {
            throw new ApiException(StatusCodes.Status400BadRequest, "Validation Failed",
                "Driver service number cannot exceed 10 characters.");
        }

        return normalized;
    }
}
