using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Features.ServiceCalendars.Services;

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

        var calendar = await context.ServiceCalendars
            .AsNoTracking()
            .Include(c => c.Exceptions)
            .FirstOrDefaultAsync(
                c => c.Id == request.ServiceCalendarId,
                ct);

        if (calendar is null)
        {
            throw new NotFoundException(
                "ServiceCalendar",
                request.ServiceCalendarId);
        }

        var ticketDates = await context.Tickets
            .Where(t => t.ScheduledTripId == request.Id)
            .Select(t => t.ServiceDate)
            .Distinct()
            .ToListAsync(ct);

        if (trip.ServiceCalendarId != request.ServiceCalendarId)
            {
                var warsawNow = TimeZoneInfo
                    .ConvertTimeBySystemTimeZoneId(
                        DateTimeOffset.UtcNow,
                        "Europe/Warsaw");

                var today = DateOnly.FromDateTime(
                    warsawNow.DateTime);

                var isOvernightTrip = trip.StopTimes.Any(st =>
                    st.ArrivalTime >= TimeSpan.FromHours(24) ||
                    st.DepartureTime >= TimeSpan.FromHours(24));

                var earliestProtectedDate = isOvernightTrip
                    ? today.AddDays(-1)
                    : today;

                foreach (var ticketDate in ticketDates)
                {
                    if (!ticketDate.HasValue)
                    {
                        throw new ConflictException(
                            "Nie można zmienić kalendarza. " +
                            "Powiązany bilet nie posiada daty podróży.");
                    }

                    // Pomijamy zakończone dni kursowania.
                    if (ticketDate.Value < earliestProtectedDate)
                        continue;

                    if (!ServiceCalendarHelper.IsOperating(
                            calendar,
                            ticketDate.Value))
                    {
                        throw new ConflictException(
                            "Nie można zmienić kalendarza, " +
                            "ponieważ istnieją zakupione bilety na dzień " +
                            $"{ticketDate.Value:dd.MM.yyyy}.");
                    }
                }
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

        if (ticketDates.Count > 0)
        {
            var timesChanged =
                request.StopTimes.Count != existingTimes.Count ||

                request.StopTimes.Any(st =>
                    !existingTimes.TryGetValue(
                        st.RouteStopId,
                        out var existing) ||

                    existing.ArrivalTime != st.ArrivalTime ||

                    existing.DepartureTime != st.DepartureTime);

            if (timesChanged)
            {
                throw new ConflictException(
                    "Nie można zmienić godzin kursu, " +
                    "ponieważ istnieją powiązane bilety.");
            }
        }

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