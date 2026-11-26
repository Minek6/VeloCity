using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.ScheduledTrips
    .Commands.UpdateScheduledTrip;

public class UpdateScheduledTripHandler(
    ApplicationDbContext context)
    : IRequestHandler<UpdateScheduledTripCommand>
{
    public async Task Handle(
        UpdateScheduledTripCommand request,
        CancellationToken ct)
    {
        var trip = await context.ScheduledTrips
            .Include(st => st.StopTimes)
            .Include(st => st.Route)
                .ThenInclude(r => r.RouteStops)
            .FirstOrDefaultAsync(
                st => st.Id == request.Id,
                ct);

        if (trip is null)
        {
            throw new NotFoundException(
                "ScheduledTrip", request.Id);
        }

        // Sprawdzenie powiązanych realizacji kursu.
        var hasTrips = await context.ScheduledTrips
            .AnyAsync(st =>
                st.Id == request.Id &&
                st.Trips.Any(),
                ct);

        if (hasTrips)
        {
            throw new ConflictException(
                "Nie można edytować kursu posiadającego " +
                "powiązane realizacje.");
        }

        // Sprawdzenie powiązanych biletów.
        var hasTickets = await context.Tickets
            .AnyAsync(t =>
                t.ScheduledTripId == request.Id,
                ct);

        if (hasTickets)
        {
            throw new ConflictException(
                "Nie można edytować kursu, " +
                "do którego przypisano bilety.");
        }

        var calendarExists = await context.ServiceCalendars
            .AnyAsync(c =>
                c.Id == request.ServiceCalendarId,
                ct);

        if (!calendarExists)
        {
            throw new NotFoundException(
                "ServiceCalendar",
                request.ServiceCalendarId);
        }

        var routeStops = trip.Route.RouteStops
            .OrderBy(rs => rs.Sequence)
            .ToList();

        if (routeStops.Count < 2)
        {
            throw new ConflictException(
                "Wariant musi posiadać minimum dwa przystanki.");
        }

        if (request.StopTimes.Count != routeStops.Count)
        {
            throw new ConflictException(
                "Należy uzupełnić czasy dla wszystkich przystanków.");
        }

        // Walidacja kolejności i chronologii.
        for (var i = 0; i < routeStops.Count; i++)
        {
            var stopTime = request.StopTimes[i];

            if (stopTime.RouteStopId != routeStops[i].Id)
            {
                throw new ConflictException(
                    "Czasy nie odpowiadają kolejności przystanków.");
            }

            if (i > 0 &&
                stopTime.ArrivalTime <
                request.StopTimes[i - 1].DepartureTime)
            {
                throw new ConflictException(
                    "Przyjazd nie może być wcześniejszy " +
                    "od poprzedniego odjazdu.");
            }
        }

        var routeStopIds = routeStops
            .Select(rs => rs.Id)
            .ToHashSet();

        // Ochrona przed niespójnymi danymi.
        if (trip.StopTimes.Any(st =>
            !routeStopIds.Contains(st.RouteStopId)))
        {
            throw new ConflictException(
                "Kurs zawiera czasy przystanków " +
                "nienależących do wariantu.");
        }

        var existingTimes = trip.StopTimes
            .ToDictionary(st => st.RouteStopId);

        foreach (var stopTime in request.StopTimes)
        {
            if (existingTimes.TryGetValue(
                stopTime.RouteStopId,
                out var existing))
            {
                // Aktualizacja istniejącego czasu.
                existing.ArrivalTime =
                    stopTime.ArrivalTime;

                existing.DepartureTime =
                    stopTime.DepartureTime;
            }
            else
            {
                // Dodanie brakującego czasu.
                context.ScheduledStopTimes.Add(
                    new ScheduledStopTime
                    {
                        ScheduledTripId = trip.Id,

                        RouteStopId =
                            stopTime.RouteStopId,

                        ArrivalTime =
                            stopTime.ArrivalTime,

                        DepartureTime =
                            stopTime.DepartureTime
                    });
            }
        }
        trip.ServiceCalendarId = request.ServiceCalendarId;

        await context.SaveChangesAsync(ct);
    }
}