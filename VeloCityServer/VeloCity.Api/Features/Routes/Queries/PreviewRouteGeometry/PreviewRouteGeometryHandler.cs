using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Common.Services.Routing;
using VeloCity.Api.Features.Routes.DTOs;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Features.Routes.Services;

namespace VeloCity.Api.Features.Routes.Queries.PreviewRouteGeometry;

public class PreviewRouteGeometryHandler(
    ApplicationDbContext context,
    IOsrmRoutingService routingService)
    : IRequestHandler<
        PreviewRouteGeometryQuery,
        RouteGeometryDto>
{
    public async Task<RouteGeometryDto> Handle(
        PreviewRouteGeometryQuery request,
        CancellationToken ct)
    {
        var route = await context.Routes
            .AsNoTracking()
            .Include(r => r.RouteStops)
                .ThenInclude(rs => rs.Stop)
            .FirstOrDefaultAsync(
                r => r.Id == request.RouteId,
                ct);

        if (route is null)
        {
            throw new NotFoundException(
                "Route", request.RouteId);
        }

        var waypoints =
            RouteGeometryHelper.GetWaypoints(route);

        RouteGeometryHelper.ValidateWaypoints(waypoints);

        if (waypoints.Any(point =>
            !double.IsFinite(point.Longitude) ||
            !double.IsFinite(point.Latitude) ||
            Math.Abs(point.Longitude) > 180 ||
            Math.Abs(point.Latitude) > 90 ||
            (point.Longitude == 0 &&
             point.Latitude == 0)))
        {
            throw new ConflictException(
                "Trasa zawiera przystanki " +
                "z niepoprawnymi współrzędnymi.");
        }

        var segments = await routingService
            .GetSegmentsAsync(waypoints, ct);

        return new RouteGeometryDto(
            route.Id,
            segments.Sum(s => s.DistanceMeters),
            segments
        );
    }
}