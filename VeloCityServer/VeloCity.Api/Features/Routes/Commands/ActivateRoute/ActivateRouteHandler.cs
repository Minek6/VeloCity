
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
                r => r.Id == request.RouteId, ct);

        if (route is null)
            throw new NotFoundException(
                "Route", request.RouteId);

        if (route.IsActive)
            return;

        if (!route.Line.IsActive)
            throw new ConflictException(
                "Linia jest nieaktywna.");

        var stops = route.RouteStops
            .OrderBy(rs => rs.Sequence)
            .ToList();

        if (stops.Count < 2)
            throw new ConflictException(
                "Trasa musi zawierać minimum dwa przystanki.");

        // Sequence: 0, 1, 2, 3...
        for (int i = 0; i < stops.Count; i++)
        {
            if (stops[i].Sequence != i)
                throw new ConflictException(
                    "Nieprawidłowa numeracja przystanków. " +
                    "Sequence musi być ciągłe od 0.");
        }

        if (stops.Any(rs => !rs.Stop.IsActive))
            throw new ConflictException(
                "Trasa zawiera nieaktywne przystanki.");

        var scheduledTrips = await context.ScheduledTrips
            .AsNoTracking()
            .Where(st => st.RouteId == route.Id)
            .Include(st => st.StopTimes)
            .ToListAsync(ct);

        // Brak kursów nie blokuje aktywacji
        // poprawnie przygotowanego wariantu.
        if (scheduledTrips.Count > 0)
        {
            var expectedIds = stops
                .Select(s => s.Id)
                .ToHashSet();

            foreach (var trip in scheduledTrips)
            {
                var stopTimes = trip.StopTimes.ToList();

                var actualIds = stopTimes
                    .Select(st => st.RouteStopId)
                    .ToList();

                // Kompletność i zgodność z trasą.
                if (actualIds.Count != expectedIds.Count ||
                    actualIds.Distinct().Count() !=
                        actualIds.Count ||
                    actualIds.Any(id =>
                        !expectedIds.Contains(id)))
                {
                    throw new ConflictException(
                        $"Kurs {trip.Id} ma niekompletny " +
                        "lub nieprawidłowy rozkład jazdy.");
                }

                var sequenceById = stops
                    .ToDictionary(s => s.Id, s => s.Sequence);

                var orderedTimes = stopTimes
                    .OrderBy(st =>
                        sequenceById[st.RouteStopId])
                    .ToList();

                TimeSpan? previousDeparture = null;

                foreach (var stopTime in orderedTimes)
                {
                    if (stopTime.DepartureTime <
                        stopTime.ArrivalTime)
                    {
                        throw new ConflictException(
                            $"Kurs {trip.Id}: odjazd jest " +
                            "wcześniejszy niż przyjazd.");
                    }

                    if (previousDeparture.HasValue &&
                        stopTime.ArrivalTime <
                        previousDeparture.Value)
                    {
                        throw new ConflictException(
                            $"Kurs {trip.Id}: godziny nie są " +
                            "zgodne z kolejnością przystanków.");
                    }

                    previousDeparture = stopTime.DepartureTime;
                }
            }
        }

        route.IsActive = true;
        await context.SaveChangesAsync(ct);
    }
}
