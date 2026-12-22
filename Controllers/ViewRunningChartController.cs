using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using slt_e_running_chart.DTOs;
using slt_e_running_chart.Services;

namespace slt_e_running_chart.Controllers;

[ApiController]
[Route("api/v1/reports")]
[Produces("application/json")]
public sealed class ViewRunningChartController(
    ViewRunningChartFiltersService filtersService,
    GenerateRunningChartService generateRunningChartService) : ControllerBase
{
    [HttpGet("ViewRunningChart")]
    [ProducesResponseType(typeof(ViewRunningChartFiltersResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ViewRunningChartFiltersResponseDto>> GetRunningChartFilters(
        CancellationToken cancellationToken)
    {
        var loggedInUser =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.Identity?.Name
            ?? "Unknown";

        var result = await filtersService.GetFiltersAsync(
            loggedInUser,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("ViewRunningChart")]
    [ProducesResponseType(typeof(GenerateRunningChartResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GenerateRunningChartResponseDto>> GenerateRunningChart(
        [FromBody] GenerateRunningChartRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await generateRunningChartService.GenerateReportAsync(
            request.VehicleNo,
            request.From,
            request.To,
            cancellationToken);

        return Ok(result);
    }
}