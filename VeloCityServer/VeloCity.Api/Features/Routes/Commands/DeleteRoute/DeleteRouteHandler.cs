using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Routes.Commands.DeleteRoute;

public class DeleteRouteHandler(
    ApplicationDbContext context)
    : IRequestHandler<DeleteRouteCommand>
{
    public async Task Handle(
        DeleteRouteCommand request,
        CancellationToken ct)
    {
        var route = await context.Routes
            .Include(r => r.RouteStops)
            .FirstOrDefaultAsync(
                r => r.Id == request.RouteId,
                ct);

        if (route is null)
        {
            throw new NotFoundException(
                "Route", request.RouteId);
        }

        if (route.IsActive)
        {
            throw new ConflictException(
                "Nie można usunąć aktywnego wariantu. " +
                "Najpierw dezaktywuj wariant.");
        }

        // Sprawdzenie powiązanych kursów.
        var hasScheduledTrips = await context.ScheduledTrips
            .AnyAsync(st =>
                st.RouteId == request.RouteId,
                ct);

        if (hasScheduledTrips)
        {
            throw new ConflictException(
                "Nie można usunąć wariantu posiadającego kursy. " +
                "Najpierw usuń kursy z rozkładu jazdy.");
        }

        // Dodatkowa kontrola powiązanych czasów.
        var hasScheduledTimes = await context.ScheduledStopTimes
            .AnyAsync(sst =>
                sst.RouteStop.RouteId == request.RouteId,
                ct);

        if (hasScheduledTimes)
        {
            throw new ConflictException(
                "Nie można usunąć wariantu posiadającego " +
                "powiązane czasy przejazdu.");
        }

        // Usunięcie przypisań przystanków.
        context.RouteStops.RemoveRange(
            route.RouteStops);

        // Usunięcie wariantu.
        context.Routes.Remove(route);

        await context.SaveChangesAsync(ct);
    }
}