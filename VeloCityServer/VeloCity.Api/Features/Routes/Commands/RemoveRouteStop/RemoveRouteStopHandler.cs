using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Routes.Commands.RemoveRouteStop;

public class RemoveRouteStopHandler(
    ApplicationDbContext context)
    : IRequestHandler<RemoveRouteStopCommand>
{
    public async Task Handle(
        RemoveRouteStopCommand request,
        CancellationToken ct)
    {
        var routeStop = await context.RouteStops
            .Include(rs => rs.Route)
            .FirstOrDefaultAsync(rs =>
                rs.Id == request.RouteStopId &&
                rs.RouteId == request.RouteId,
                ct);

        if (routeStop is null)
        {
            throw new NotFoundException(
                "RouteStop", request.RouteStopId);
        }

        if (routeStop.Route is null)
        {
            throw new NotFoundException(
                "Route", request.RouteId);
        }

        if (routeStop.Route.IsActive)
        {
            throw new ConflictException(
                "Nie można usuwać przystanków z aktywnego wariantu. " +
                "Najpierw dezaktywuj trasę.");
        }

        var hasExecutedTrips = await context.ScheduledTrips
            .AnyAsync(st =>
                st.RouteId == request.RouteId &&
                st.Trips.Any(),
                ct);

        if (hasExecutedTrips)
        {
            throw new ConflictException(
                "Nie można usuwać przystanków z wariantu " +
                "posiadającego powiązane realizacje kursów.");
        }

        var hasScheduledTimes = await context.ScheduledStopTimes
            .AnyAsync(sst =>
                sst.ScheduledTrip.RouteId == request.RouteId ||
                sst.RouteStop.RouteId == request.RouteId,
                ct);

        if (hasScheduledTimes)
        {
            throw new ConflictException(
                "Nie można usuwać przystanków z wariantu " +
                "posiadającego zapisane czasy przejazdu.");
        }

        context.RouteStops.Remove(routeStop);

        await context.SaveChangesAsync(ct);
    }
}
