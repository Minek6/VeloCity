using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Common.Services.Routing;
using VeloCity.Api.Features.Routes.DTOs;
using VeloCity.Api.Features.Routes.Services;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Routes.Commands
    .GenerateRouteGeometry;

public class GenerateRouteGeometryHandler(
    ApplicationDbContext context,
    IOsrmRoutingService routingService)
    : IRequestHandler<
        GenerateRouteGeometryCommand,
        RouteGeometryDto>
{
    public async Task<RouteGeometryDto> Handle(
        GenerateRouteGeometryCommand request,
        CancellationToken ct)
    {
        var route = await context.Routes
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

        RouteGeometryHelper.ValidateWaypoints(
            waypoints);

        var inputHash =
            RouteGeometryHelper.CalculateHash(
                waypoints);

        var segments = await routingService
            .GetSegmentsAsync(waypoints, ct);

        var geometry = new RouteGeometryDto(
            route.Id,
            segments.Sum(s => s.DistanceMeters),
            segments
        );

        route.GeometryJson =
            JsonSerializer.Serialize(geometry);

        route.GeometryInputHash = inputHash;

        route.GeometryGeneratedAt = DateTime.UtcNow;

        await context.SaveChangesAsync(ct);

        return geometry;
    }
}