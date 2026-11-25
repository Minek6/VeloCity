using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using VeloCity.Api.Features.ServiceCalendars.Commands.CreateServiceCalendar;
using VeloCity.Api.Features.ServiceCalendars.Commands.CreateServiceCalendarException;
using VeloCity.Api.Models;
using VeloCity.Api.Features.ServiceCalendars.DTOs;
using VeloCity.Api.Features.ServiceCalendars.Queries.GetServiceCalendars;
using VeloCity.Api.Features.ServiceCalendars.Commands.UpdateServiceCalendar;
using VeloCity.Api.Features.ServiceCalendars.Commands.DeleteServiceCalendar;
using VeloCity.Api.Features.ServiceCalendars.Queries.GetServiceCalendarExceptions;
using VeloCity.Api.Features.ServiceCalendars.Commands.DeleteServiceCalendarException;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Controllers;

[ApiController]
[Route("service-calendars")]
public class ServiceCalendarsController(IMediator mediator)
    : ControllerBase
{
    //create service calendar
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateServiceCalendar(
        [FromBody] CreateServiceCalendarCommand command,
        CancellationToken ct)
    {
        var id = await mediator.Send(command, ct);

        return StatusCode(StatusCodes.Status201Created, id);
    }

    //create exception for service calendar
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost("{id:int}/exceptions")]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateException(
        int id,
        [FromBody] CreateServiceCalendarExceptionRequest request,
        CancellationToken cancellationToken)
    {
        var exceptionId = await mediator.Send(
            new CreateServiceCalendarExceptionCommand(
                id,
                request.Date,
                request.IsAdded),
            cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            exceptionId);
    }

    //get service calendars
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet]
    [ProducesResponseType(
        typeof(List<ServiceCalendarDto>),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetServiceCalendars(
        CancellationToken ct)
    {
        var response = await mediator.Send(
            new GetServiceCalendarsQuery(),
            ct);

        return Ok(response);
    }

    //admin only update service calendar
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateServiceCalendar(
        int id,
        [FromBody] UpdateServiceCalendarRequest request,
        CancellationToken ct)
    {
        await mediator.Send(
            new UpdateServiceCalendarCommand(
                id,
                request.Name,
                request.ValidFrom,
                request.ValidTo,
                request.Monday,
                request.Tuesday,
                request.Wednesday,
                request.Thursday,
                request.Friday,
                request.Saturday,
                request.Sunday),
            ct);

        return NoContent();
    }

    //admin only delete service calendar
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteServiceCalendar(
        int id,
        CancellationToken ct)
    {
        await mediator.Send(
            new DeleteServiceCalendarCommand(id),
            ct);

        return NoContent();
    }

    //admin only get service calendar exceptions
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet("{id:int}/exceptions")]
    [ProducesResponseType(
        typeof(List<ServiceCalendarExceptionDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetExceptions(
        int id,
        CancellationToken ct)
    {
        var exceptions = await mediator.Send(
            new GetServiceCalendarExceptionsQuery(id),
            ct);

        return Ok(exceptions);
    }

    //admin only delete service calendar exception
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpDelete("{id:int}/exceptions/{exceptionId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteException(
        int id,
        int exceptionId,
        CancellationToken ct)
    {
        await mediator.Send(
            new DeleteServiceCalendarExceptionCommand(
                id,
                exceptionId),
            ct);

        return NoContent();
    }
}

public record CreateServiceCalendarExceptionRequest(
    DateOnly Date,
    bool IsAdded
);

public record UpdateServiceCalendarRequest(
    string Name,
    DateOnly ValidFrom,
    DateOnly ValidTo,
    bool Monday,
    bool Tuesday,
    bool Wednesday,
    bool Thursday,
    bool Friday,
    bool Saturday,
    bool Sunday
);
