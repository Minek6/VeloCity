using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Routes.Commands.ActivateRoute;

public class ActivateRouteHandler(
    ApplicationDbContext context)
    : IRequestHandler<ActivateRouteCommand>
{
    public async Task Handle(
        ActivateRouteCommand request,
        CancellationToken ct)
    {
        var route = await context.Routes
            .Include(r => r.Line)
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

        if (route.IsActive)
            return;

        if (!route.Line.IsActive)
        {
            throw new ConflictException(
                "Nie można aktywować wariantu, " +
                "ponieważ linia jest nieaktywna.");
        }

        var stops = route.RouteStops
            .OrderBy(rs => rs.Sequence)
            .ToList();

        // Minimum dwa przystanki.
        if (stops.Count < 2)
        {
            throw new ConflictException(
                "Trasa musi zawierać minimum dwa przystanki.");
        }

        // Numeracja musi być ciągła i zaczynać się od 1.
        for (int i = 0; i < stops.Count; i++)
        {
            if (stops[i].Sequence != i + 1)
            {
                throw new ConflictException(
                    "Kolejność przystanków jest nieprawidłowa. " +
                    "Sequence musi zaczynać się od 1 " +
                    "i nie może zawierać luk.");
            }
        }

        // Wszystkie przystanki muszą być aktywne.
        if (stops.Any(rs => !rs.Stop.IsActive))
        {
            throw new ConflictException(
                "Trasa zawiera nieaktywne przystanki.");
        }

        // Nie aktywujemy jeszcze wariantów
        // z istniejącymi kursami bez sprawdzenia rozkładów.
        var hasScheduledTrips = await context.ScheduledTrips
            .AnyAsync(st => st.RouteId == route.Id, ct);

        if (hasScheduledTrips)
        {
            throw new ConflictException(
                "Wariant ma powiązane kursy. " +
                "Przed aktywacją wymagana jest " +
                "walidacja rozkładów jazdy.");
        }

        route.IsActive = true;

        await context.SaveChangesAsync(ct);
    }
}
