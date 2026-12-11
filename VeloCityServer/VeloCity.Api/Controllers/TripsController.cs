using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VeloCity.Api.Features.Trips.Commands.CreateTrip;
using VeloCity.Api.Features.Trips.Commands.UpdateTrip;
using VeloCity.Api.Features.Trips.Commands.ChangeTripStatus;
using VeloCity.Api.Features.Trips.Commands.RecordTripStopEvent;
using VeloCity.Api.Features.Trips.DTOs;
using VeloCity.Api.Features.Trips.Queries.GetTrips;
using VeloCity.Api.Features.Trips.Queries.GetMyTrips;
using VeloCity.Api.Features.Trips.Queries.GetTrip;
using VeloCity.Api.Features.Trips.Queries.GetTripStatusHistory;
using VeloCity.Api.Features.Trips.Queries.GetTripPlannedStopTimes;
using VeloCity.Api.Features.Trips.Queries.GetMyTripDetails;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class TripsController(IMediator mediator) : ControllerBase
{
    //ADMIN ONLY: create trip
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateTrip(
        [FromBody] CreateTripBody body,
        CancellationToken ct)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Unauthorized();
        }

        var command = new CreateTripCommand(
            body.ScheduledTripId,
            body.VehicleId,
            body.DriverId,
            body.Date,
            userId);

        var tripId = await mediator.Send(command, ct);

        return CreatedAtAction(
            nameof(GetTrip),
            new { id = tripId },
            new { Id = tripId });
    }

    //ADMIN ONLY: get trip by id
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TripDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTrip(int id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetTripQuery(id), ct);
        return Ok(result);
    }

    //ADMIN ONLY: get all trips
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet]
    public async Task<IActionResult> GetTrips([FromQuery] GetTripsQuery query, CancellationToken ct)
    {
        var result = await mediator.Send(query, ct);
        return Ok(result);
    }

    //ADMIN ONLY: update trip
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateTrip(
        int id,
        [FromBody] UpdateTripBody body,
        CancellationToken ct)
    {
        var command = new UpdateTripCommand(
            id,
            body.VehicleId,
            body.DriverId);

        await mediator.Send(command, ct);

        return NoContent();
    }

    //admin only: get trip status history
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet("{id:int}/status-history")]
    public async Task<IActionResult> GetStatusHistory(
        int id,
        CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetTripStatusHistoryQuery(id),
            ct);

        return Ok(result);
    }

    //admin only: get planned stop times for trip
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet("{id:int}/planned-stop-times")]
    [ProducesResponseType(
        typeof(List<TripPlannedStopTimeDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPlannedStopTimes(
        int id,
        CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetTripPlannedStopTimesQuery(id),
            ct);

        return Ok(result);
    }

    //admin driver only: start trip
    [Authorize(Roles = "Admin,Driver")]
    [HttpPost("{id:int}/start")]
    public async Task<IActionResult> StartTrip(
        int id,
        CancellationToken ct)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Unauthorized();
        }

        await mediator.Send(
            new ChangeTripStatusCommand(
                id,
                TripStatus.InProgress,
                userId),
            ct);

        return NoContent();
    }

    // DRIVER ONLY: get assigned trips
    [Authorize(Roles = nameof(UserRole.Driver))]
    [HttpGet("my")]
    [ProducesResponseType(
        typeof(List<TripDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyTrips(
        CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetMyTripsQuery(),
            ct);

        return Ok(result);
    }

    // DRIVER ONLY: get assigned trip details
    [Authorize(Roles = nameof(UserRole.Driver))]
    [HttpGet("my/{id:int}")]
    [ProducesResponseType(
        typeof(DriverTripDetailsDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyTripDetails(
        int id,
        CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetMyTripDetailsQuery(id),
            ct);

        return Ok(result);
    }

    //admin driver only: complete trip
    [Authorize(Roles = "Admin,Driver")]
    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> CompleteTrip(
        int id,
        CancellationToken ct)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Unauthorized();
        }

        await mediator.Send(
            new ChangeTripStatusCommand(
                id,
                TripStatus.Completed,
                userId),
            ct);

        return NoContent();
    }

    //admin driver only: cancel trip
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> CancelTrip(
        int id,
        [FromBody] CancelTripBody body,
        CancellationToken ct)
    {
        if (!int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId))
        {
            return Unauthorized();
        }

        await mediator.Send(
            new ChangeTripStatusCommand(
                id,
                TripStatus.Cancelled,
                userId,
                body.Reason),
            ct);

        return NoContent();
    }

    // DRIVER ONLY: record arrival at stop
    [Authorize(Roles = nameof(UserRole.Driver))]
    [HttpPost("my/{id:int}/stops/{routeStopId:int}/arrival")]
    public async Task<IActionResult> RecordArrival(
        int id,
        int routeStopId,
        CancellationToken ct)
    {
        await mediator.Send(
            new RecordTripStopEventCommand(
                id,
                routeStopId,
                TripStopEvent.Arrival),
            ct);

        return NoContent();
    }

    // DRIVER ONLY: record departure from stop
    [Authorize(Roles = nameof(UserRole.Driver))]
    [HttpPost("my/{id:int}/stops/{routeStopId:int}/departure")]
    public async Task<IActionResult> RecordDeparture(
        int id,
        int routeStopId,
        CancellationToken ct)
    {
        await mediator.Send(
            new RecordTripStopEventCommand(
                id,
                routeStopId,
                TripStopEvent.Departure),
            ct);

        return NoContent();
    }
}

public record CreateTripBody(
    int ScheduledTripId,
    int VehicleId,
    int DriverId,
    DateOnly Date
);

public record UpdateTripBody(
    int VehicleId,
    int DriverId
);

public record CancelTripBody(string Reason);
