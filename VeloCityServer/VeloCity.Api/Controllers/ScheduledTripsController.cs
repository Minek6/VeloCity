using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using VeloCity.Api.Features.ScheduledTrips.DTOs;
using VeloCity.Api.Features.ScheduledTrips.Queries.GetScheduledTripDetails;
using VeloCity.Api.Features.ScheduledTrips.Queries.GetScheduledTrips;
using VeloCity.Api.Features.ScheduledTrips.Queries.GetAdminScheduledTrips;
using VeloCity.Api.Features.ScheduledTrips.Commands.CreateScheduledTrip;
using VeloCity.Api.Features.ScheduledTrips.Commands.UpdateScheduledTrip;
using VeloCity.Api.Features.ScheduledTrips.Commands.DeleteScheduledTrip;
using VeloCity.Api.Features.ScheduledTrips.Queries.GetPassengerTripDetails;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Controllers;

[ApiController]
[Route("scheduled-trips")]
public class ScheduledTripsController(IMediator mediator) : ControllerBase
{
    //admin only get scheduled trips
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ScheduledTripDetailsDto),StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetScheduledTripDetails(
        int id,
        CancellationToken ct)
    {
        var response = await mediator.Send(
            new GetScheduledTripDetailsQuery(id), ct);

        return Ok(response);
    }

    //get passenger trip details
    [AllowAnonymous]
    [HttpGet("{id:int}/passenger-details")]
    public async Task<ActionResult<PassengerTripDetailsDto>>
        GetPassengerTripDetails(
            int id,
            [FromQuery] DateOnly? serviceDate,
            CancellationToken ct)
    {
        if (!serviceDate.HasValue ||
            serviceDate.Value == DateOnly.MaxValue)
        {
            return BadRequest(
                "Podaj poprawną datę kursowania.");
        }

        var result = await mediator.Send(
            new GetPassengerTripDetailsQuery(
                id,
                serviceDate.Value),
            ct);

        return Ok(result);
    }

    //admin only get active scheduled trips
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet]
    [ProducesResponseType(typeof(List<ScheduledTripListItemDto>),StatusCodes.Status200OK)]
    public async Task<IActionResult> GetScheduledTrips(
        [FromQuery] DateOnly date,
        [FromQuery] int? lineId,
        CancellationToken ct)
    {
        var response = await mediator.Send(
            new GetScheduledTripsQuery(date, lineId),
            ct
        );

        return Ok(response);
    }

    //admin only get all scheduled trips
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet("admin")]
    [ProducesResponseType(
        typeof(List<AdminScheduledTripDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAdminScheduledTrips(
        CancellationToken ct)
    {
        var response = await mediator.Send(
            new GetAdminScheduledTripsQuery(),
            ct);

        return Ok(response);
    }

    //admin only create scheduled trips
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateScheduledTripCommand command,
        CancellationToken cancellationToken)
    {
        var scheduledTripId = await mediator.Send(
            command,
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            scheduledTripId);
    }

    //admin only update scheduled trips
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateScheduledTripRequest request,
        CancellationToken ct)
    {
        await mediator.Send(
            new UpdateScheduledTripCommand(
                id,
                request.ServiceCalendarId,
                request.StopTimes),
            ct);

        return NoContent();
    }

    //admin only delete scheduled trips
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken ct)
    {
        await mediator.Send(
            new DeleteScheduledTripCommand(id),
            ct);

        return NoContent();
    }
}

public record UpdateScheduledTripRequest(
    int ServiceCalendarId,
    List<CreateScheduledStopTimeDto> StopTimes
);


