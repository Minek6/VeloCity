using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Routes.Commands.UpdateRoute;

public class UpdateRouteHandler(
    ApplicationDbContext context)
    : IRequestHandler<UpdateRouteCommand>
{
    public async Task Handle(
        UpdateRouteCommand request,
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
                "Route",
                request.RouteId);
        }

        // Dodatkowe zabezpieczenia przy zmianie kierunku.
        if (route.Direction != request.Direction)
        {
            if (route.IsActive)
            {
                throw new ConflictException(
                    "Nie można zmienić kierunku " +
                    "aktywnego wariantu.");
            }

            if (route.RouteStops.Count > 0)
            {
                throw new ConflictException(
                    "Nie można zmienić kierunku wariantu " +
                    "posiadającego przystanki.");
            }

            var hasScheduledTrips = await context.ScheduledTrips
                .AnyAsync(st =>
                    st.RouteId == route.Id,
                    ct);

            if (hasScheduledTrips)
            {
                throw new ConflictException(
                    "Nie można zmienić kierunku wariantu " +
                    "posiadającego kursy.");
            }
        }

        route.Name = request.Name.Trim();

        route.Direction = request.Direction;

        await context.SaveChangesAsync(ct);
    }
}