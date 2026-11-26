using MediatR;
using Microsoft.AspNetCore.Mvc;
using VeloCity.Api.Features.Connections.DTOs;
using VeloCity.Api.Features.Connections.Queries.SearchConnections;

namespace VeloCity.Api.Controllers;

[ApiController]
[Route("api/connections")]
public class ConnectionsController(IMediator mediator)
    : ControllerBase
{
    [HttpGet("search")]
    [ProducesResponseType(
        typeof(ConnectionSearchResponse),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Search(
        [FromQuery] int fromStopId,
        [FromQuery] int toStopId,
        [FromQuery] DateOnly? date,
        [FromQuery] TimeOnly? time,
        CancellationToken ct)
    {
        if (!date.HasValue)
        {
            return BadRequest(
                "Podaj datę podróży.");
        }

        var connections = await mediator.Send(
            new SearchConnectionsQuery(
                fromStopId,
                toStopId,
                date.Value,
                time ?? TimeOnly.MinValue),
            ct);

        return Ok(new ConnectionSearchResponse(
            date.Value,
            connections.Count,
            connections));
    }
}

public record ConnectionSearchResponse(
    DateOnly Date,
    int Count,
    List<ConnectionDto> Connections
);