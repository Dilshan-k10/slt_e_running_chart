using System.Globalization;
using System.Security.Claims;
using ERunningChart.Api.Authorization;
using ERunningChart.Api.DTOs;
using ERunningChart.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERunningChart.Api.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.SuperAdmin + "," + RoleNames.Admin)]
[Route("api/v1/manual-trip-info")]
[Produces("application/json")]
public sealed class ManualTripInfoController(ManualTripInfoRepository repository) : ControllerBase
{
    [HttpGet(Name = "GetEligibleManualTripVehicles")]
    [ProducesResponseType<IReadOnlyList<ManualTripVehicleDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ManualTripVehicleDto>>> GetVehicles(
        CancellationToken cancellationToken)
    {
        var vehicles = await repository.GetEligibleVehiclesAsync(cancellationToken);
        return Ok(vehicles);
    }

    [HttpPost("search", Name = "SearchManualTripInfo")]
    [ProducesResponseType<ManualTripSearchResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ManualTripSearchResponseDto>> Search(
        [FromBody] ManualTripVehicleRequestDto request,
        CancellationToken cancellationToken)
    {
        var vehicle = await repository.GetEligibleVehicleAsync(
            request.VehicleNo.Trim(),
            cancellationToken);

        if (vehicle is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Vehicle not found.",
                Detail = "The selected vehicle is not available for manual trip information."
            });
        }

        var records = await repository.GetManualTripRecordsAsync(
            vehicle.VehicleNo,
            cancellationToken);
        var selectedRecord = records.FirstOrDefault();
        var details = selectedRecord is null
            ? null
            : await repository.GetTripDetailsAsync(
                selectedRecord.VehicleNo,
                selectedRecord.EventDate,
                cancellationToken);

        return Ok(new ManualTripSearchResponseDto(vehicle.VehicleNo, records, details));
    }

    [HttpPost("entries", Name = "CreateManualTripEntry")]
    [ProducesResponseType<ManualTripEntryResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ManualTripEntryResponseDto>> CreateManualTripEntry(
        [FromBody] CreateManualTripEntryRequestDto request,
        CancellationToken cancellationToken)
    {
        var vehicle = await repository.GetEligibleVehicleAsync(
            request.VehicleNo.Trim(),
            cancellationToken);

        if (vehicle is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Vehicle not found.",
                Detail = "The selected vehicle is not available for manual trip information."
            });
        }

        var eventDate = request.EventDate!.Value;
        if (eventDate >= DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(
                nameof(request.EventDate),
                "Manual trip entries cannot be recorded for today or a future date.");
            return ValidationProblem(ModelState);
        }

        var isDriverRequired = !vehicle.VehicleType.Contains(
            "HIRED",
            StringComparison.OrdinalIgnoreCase);
        if (isDriverRequired && string.IsNullOrWhiteSpace(request.DriverName))
        {
            ModelState.AddModelError(
                nameof(request.DriverName),
                "A driver name is required for non-hired vehicles.");
            return ValidationProblem(ModelState);
        }

        var approvedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(approvedBy))
        {
            return Unauthorized();
        }

        var saveStatus = await repository.CreateManualTripEntryAsync(
            request,
            vehicle.VehicleNo,
            approvedBy,
            eventDate,
            cancellationToken);

        switch (saveStatus)
        {
            case ManualTripEntrySaveStatus.MonthlySummaryApproved:
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Monthly summary already approved.",
                    Detail = "A manual trip cannot be entered after the vehicle's monthly summary has been approved."
                });
            case ManualTripEntrySaveStatus.EntryAlreadyExists:
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Trip information already exists.",
                    Detail = "Trip information already exists for this vehicle and date."
                });
            case ManualTripEntrySaveStatus.InvalidPurpose:
                ModelState.AddModelError(nameof(request.Purpose), "Select a valid trip purpose.");
                return ValidationProblem(ModelState);
            case ManualTripEntrySaveStatus.Created:
                break;
            default:
                throw new InvalidOperationException(
                    $"Unexpected manual trip save status: {saveStatus}.");
        }

        var dateTime = eventDate.ToDateTime(TimeOnly.MinValue);
        var response = new ManualTripEntryResponseDto(
            new ManualTripRecordDto(vehicle.VehicleNo, dateTime, request.Mileage, "MANUAL"),
            new ManualTripDetailsDto(
                request.StartLocation.Trim(),
                request.TripInfo.Trim(),
                string.IsNullOrWhiteSpace(request.Purpose) ? null : request.Purpose.Trim()));

        return CreatedAtRoute(
            "GetManualTripEntry",
            new
            {
                vehicleNo = vehicle.VehicleNo,
                eventDate = eventDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            },
            response);
    }

    [HttpGet("entries/{vehicleNo}/{eventDate}", Name = "GetManualTripEntry")]
    [ProducesResponseType<ManualTripEntryResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ManualTripEntryResponseDto>> GetManualTripEntry(
        [FromRoute] string vehicleNo,
        [FromRoute] DateOnly eventDate,
        CancellationToken cancellationToken)
    {
        var entry = await repository.GetManualTripEntryAsync(
            vehicleNo,
            eventDate,
            cancellationToken);

        if (entry is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Manual trip entry not found."
            });
        }

        return Ok(entry);
    }

    [HttpPost("new-entry-form", Name = "GetManualTripEntryForm")]
    [ProducesResponseType<ManualTripEntryFormDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ManualTripEntryFormDto>> GetNewEntryForm(
        [FromBody] ManualTripEntryFormRequestDto request,
        CancellationToken cancellationToken)
    {
        var vehicle = await repository.GetEligibleVehicleAsync(
            request.VehicleNo.Trim(),
            cancellationToken);

        if (vehicle is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Vehicle not found.",
                Detail = "The selected vehicle is not available for manual trip information."
            });
        }

        var purposes = await repository.GetTripPurposesAsync(cancellationToken);
        var isDriverRequired = !vehicle.VehicleType.Contains(
            "HIRED",
            StringComparison.OrdinalIgnoreCase);

        return Ok(new ManualTripEntryFormDto(
            vehicle.VehicleNo,
            vehicle.VehicleType,
            request.EventDate,
            purposes,
            MinimumMileage: 1,
            MaximumMileage: 9999.999m,
            IsDriverRequired: isDriverRequired));
    }
}
