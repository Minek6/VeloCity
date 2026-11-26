using MediatR;
using VeloCity.Api.Features.Connections.DTOs;

namespace VeloCity.Api.Features.Connections
    .Queries.SearchConnections;

public record SearchConnectionsQuery(
    int FromStopId,
    int ToStopId,
    DateOnly Date,
    TimeOnly Time
) : IRequest<List<ConnectionDto>>;