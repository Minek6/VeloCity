using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Routes.DTOs;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Routes.Queries.GetRouteDetails;

public class GetRouteDetailsHandler(
    ApplicationDbContext context)
    : IRequestHandler<GetRouteDetailsQuery, RouteDetailsDto>
{
    public async Task<RouteDetailsDto> Handle(
        GetRouteDetailsQuery request,
        CancellationToken ct)
    {
        var route = await context.Routes
            .AsNoTracking()
            .Where(r => r.Id == request.RouteId)
            .Select(r => new RouteDetailsDto(
                r.Id,
                r.LineId,
                r.Name,
                r.Direction,
                r.ExternalVariantId,
                r.IsActive,
                r.RouteStops
                    .OrderBy(rs => rs.Sequence)
                    .ThenBy(rs => rs.Id)
                    .Select(rs => new RouteStopDto(
                        rs.Id,
                        rs.StopId,
                        rs.Stop.Name,
                        rs.Sequence
                    ))
                    .ToList()
            ))
            .FirstOrDefaultAsync(ct);

        if (route is null)
        {
            throw new NotFoundException(
                "Route", request.RouteId);
        }

        return route;
    }
}
