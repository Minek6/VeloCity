using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Routes.DTOs;
using VeloCity.Api.Features.Routes.Services;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Routes.Queries
    .GetRouteGeometryStatus;

public class GetRouteGeometryStatusHandler(
    ApplicationDbContext context)
    : IRequestHandler<
        GetRouteGeometryStatusQuery,
        RouteGeometryStatusDto>
{
    public async Task<RouteGeometryStatusDto> Handle(
        GetRouteGeometryStatusQuery request,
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

        var canGenerate = true;

        try
        {
            RouteGeometryHelper.ValidateWaypoints(
                waypoints);
        }
        catch (ConflictException)
        {
            canGenerate = false;
        }

        var geometry = canGenerate
            ? RouteGeometryHelper.GetSavedGeometry(route)
            : null;

        var status = geometry is not null
            ? "Current"
            : string.IsNullOrWhiteSpace(route.GeometryJson)
                ? "Missing"
                : "Outdated";

        return new RouteGeometryStatusDto(
            route.Id,
            status,
            route.GeometryGeneratedAt,
            canGenerate,
            waypoints,
            geometry
        );
    }
}