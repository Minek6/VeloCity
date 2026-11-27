using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using VeloCity.Api.Features.Routes.Commands.CreateRoute;
using VeloCity.Api.Features.Routes.Commands.AddRouteStop;
using VeloCity.Api.Features.Routes.Commands.ActivateRoute;
using VeloCity.Api.Features.Routes.Commands.DeactivateRoute;
using VeloCity.Api.Features.Routes.Commands.RemoveRouteStop;
using VeloCity.Api.Features.Routes.DTOs;
using VeloCity.Api.Features.Routes.Queries.GetRouteDetails;
using VeloCity.Api.Features.Routes.Commands.UpdateRouteStopSequence;
using VeloCity.Api.Features.Routes.Commands.UpdateRoute;
using VeloCity.Api.Features.Routes.Commands.DeleteRoute;
using VeloCity.Api.Features.Routes.Queries.PreviewRouteGeometry;
using VeloCity.Api.Features.Routes.Commands.GenerateRouteGeometry;
using VeloCity.Api.Features.Routes.Queries.GetRouteGeometry;
using VeloCity.Api.Features.Routes.Queries.GetRouteGeometryStatus;
using VeloCity.Api.Models.Enums;


namespace VeloCity.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class RoutesController(IMediator mediator) : ControllerBase
{
    //admin only get route details
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(RouteDetailsDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetRouteDetails(
        int id,
        CancellationToken ct)
    {
        var route = await mediator.Send(
            new GetRouteDetailsQuery(id),
            ct);

        return Ok(route);
    }

    // admin only, preview route geometry
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet("{id:int}/geometry/preview")]
    public async Task<ActionResult<RouteGeometryDto>>
        PreviewRouteGeometry(
            int id,
            CancellationToken ct)
    {
        var result = await mediator.Send(
            new PreviewRouteGeometryQuery(id),
            ct);

        return Ok(result);
    }

    // admin only, get route geometry
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet("{id:int}/geometry")]
    public async Task<ActionResult<RouteGeometryDto>>
        GetRouteGeometry(
            int id,
            CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetRouteGeometryQuery(id),
            ct);

        return Ok(result);
    }

    // admin only, generate route geometry
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost("{id:int}/geometry/generate")]
    public async Task<ActionResult<RouteGeometryDto>>
        GenerateRouteGeometry(
            int id,
            CancellationToken ct)
    {
        var result = await mediator.Send(
            new GenerateRouteGeometryCommand(id),
            ct);

        return Ok(result);
    }

    // admin only, get route geometry status
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpGet("{id:int}/geometry/status")]
    public async Task<ActionResult<RouteGeometryStatusDto>>
        GetRouteGeometryStatus(
            int id,
            CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetRouteGeometryStatusQuery(id),
            ct);

        return Ok(result);
    }

    // admin only, activate route
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPut("{id:int}/activate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActivateRoute(
        int id,
        CancellationToken ct)
    {
        await mediator.Send(
            new ActivateRouteCommand(id), ct);

        return NoContent();
    }

    // admin only, deactivate route
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPut("{id:int}/deactivate")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateRoute(
        int id,
        CancellationToken ct)
    {
        await mediator.Send(
            new DeactivateRouteCommand(id), ct);

        return NoContent();
    }


    // admin only, create route
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateRoute(
        [FromBody] CreateRouteCommand command,
        CancellationToken ct)
    {
        var id = await mediator.Send(command, ct);

        return StatusCode(StatusCodes.Status201Created, id);
    }

    //admin only, update route
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateRoute(
        int id,
        [FromBody] UpdateRouteRequest request,
        CancellationToken ct)
    {
        await mediator.Send(
            new UpdateRouteCommand(
                id,
                request.Name,
                request.Direction),
            ct);

        return NoContent();
    }

    public record UpdateRouteRequest(
        string Name,
        int Direction
    );

    //admin only, remove route stop
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpDelete("{id:int}/stops/{routeStopId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveRouteStop(
        int id,
        int routeStopId,
        CancellationToken ct)
    {
        await mediator.Send(
            new RemoveRouteStopCommand(
                id,
                routeStopId),
            ct);

        return NoContent();
    }

    //admin only add route stop
    [HttpPost("{id:int}/stops")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddRouteStop(
        int id,
        [FromBody] AddRouteStopRequest request,
        CancellationToken ct)
    {
        var routeStopId = await mediator.Send(
            new AddRouteStopCommand(
                id,
                request.StopId,
                request.Sequence),
            ct);

        return StatusCode(
            StatusCodes.Status201Created,
            routeStopId);
    }

    public record AddRouteStopRequest(
        int StopId,
        int Sequence
    );

    //admin only update route stop sequence
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPut("{id:int}/stops/sequence")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateRouteStopSequence(
        int id,
        [FromBody] UpdateRouteStopSequenceRequest request,
        CancellationToken ct)
    {
        await mediator.Send(
            new UpdateRouteStopSequenceCommand(
                id,
                request.RouteStopIds),
            ct);

        return NoContent();
    }

    public record UpdateRouteStopSequenceRequest(
        List<int> RouteStopIds
    );

    // admin only, delete route
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeleteRoute(
        int id,
        CancellationToken ct)
    {
        await mediator.Send(
            new DeleteRouteCommand(id),
            ct);

        return NoContent();
    }
}
