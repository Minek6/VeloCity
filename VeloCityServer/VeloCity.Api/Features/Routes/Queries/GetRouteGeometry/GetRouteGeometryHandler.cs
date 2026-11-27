using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Routes.DTOs;
using VeloCity.Api.Features.Routes.Services;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Routes.Queries
    .GetRouteGeometry;

public class GetRouteGeometryHandler(
    ApplicationDbContext context)
    : IRequestHandler<
        GetRouteGeometryQuery,
        RouteGeometryDto>
{
    public async Task<RouteGeometryDto> Handle(
        GetRouteGeometryQuery request,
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

        var geometry =
            RouteGeometryHelper.GetSavedGeometry(
                route);

        if (geometry is null)
        {
            throw new ConflictException(
                "Geometria trasy nie została " +
                "wygenerowana lub jest nieaktualna.");
        }

        return geometry;
    }
}