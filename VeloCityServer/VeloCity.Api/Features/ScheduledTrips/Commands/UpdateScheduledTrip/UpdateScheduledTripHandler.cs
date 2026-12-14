using System.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Models.Enums;
using VeloCity.Api.Features.ServiceCalendars.Services;
using VeloCity.Api.Features.Tickets.Services;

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
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        try
        {
            await UpdateAsync(request, ct);

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg &&
                  pg.SqlState == "40001")
        {
            throw new ConflictException(
                "Wystąpił konflikt równoczesnych operacji. " +
                "Odśwież dane i spróbuj ponownie.");
        }
        catch (PostgresException ex)
            when (ex.SqlState == "40001")
        {
            throw new ConflictException(
                "Wystąpił konflikt równoczesnych operacji.");
        }
    }

    private async Task UpdateAsync(
        UpdateScheduledTripCommand request,
        CancellationToken ct)
    {
        var trip = await context.ScheduledTrips
            .Include(st => st.StopTimes)
            .Include(st => st.Route)
                .ThenInclude(r => r.RouteStops)
            .FirstOrDefaultAsync(
                st => st.Id == request.Id, ct)

            ?? throw new NotFoundException(
                "ScheduledTrip", request.Id);

        var calendar = await context.ServiceCalendars
            .AsNoTracking()
            .Include(c => c.Exceptions)
            .FirstOrDefaultAsync(
                c => c.Id == request.ServiceCalendarId, ct)

            ?? throw new NotFoundException(
                "ServiceCalendar", request.ServiceCalendarId);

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
                "Należy uzupełnić czasy wszystkich przystanków.");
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

            if (stopTime.ArrivalTime < TimeSpan.Zero ||
                stopTime.DepartureTime < stopTime.ArrivalTime ||
                stopTime.DepartureTime >= TimeSpan.FromHours(48))
            {
                throw new ConflictException(
                    "Nieprawidłowe godziny przyjazdu lub odjazdu.");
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

        if (trip.StopTimes.Any(st =>
            !routeStopIds.Contains(st.RouteStopId)))
        {
            throw new ConflictException(
                "Kurs zawiera czasy przystanków " +
                "nienależących do wariantu.");
        }

        var existingTimes = trip.StopTimes
            .ToDictionary(st => st.RouteStopId);

        var timesChanged =
            request.StopTimes.Count != existingTimes.Count ||

            request.StopTimes.Any(st =>
                !existingTimes.TryGetValue(
                    st.RouteStopId,
                    out var existing) ||

                existing.ArrivalTime != st.ArrivalTime ||

                existing.DepartureTime != st.DepartureTime);

        var calendarChanged =
            trip.ServiceCalendarId != request.ServiceCalendarId;

        if (!timesChanged && !calendarChanged)
            return;

        var now = TicketJourneyTime.GetWarsawNow();

        var ticketDates = await context.Tickets
            .Where(t => t.ScheduledTripId == trip.Id)
            .Select(t => t.ServiceDate)
            .Distinct()
            .ToListAsync(ct);

        // Ochrona zakupionych biletów.
        if (timesChanged && ticketDates.Count > 0)
        {
            throw new ConflictException(
                "Nie można zmienić godzin kursu, " +
                "ponieważ istnieją powiązane bilety.");
        }

        if (calendarChanged)
        {
            var today = DateOnly.FromDateTime(now);

            var isOvernightTrip = trip.StopTimes.Any(st =>
                st.ArrivalTime >= TimeSpan.FromHours(24) ||
                st.DepartureTime >= TimeSpan.FromHours(24));

            var earliestProtectedDate = isOvernightTrip
                ? today.AddDays(-1)
                : today;

            foreach (var date in ticketDates)
            {
                if (!date.HasValue)
                {
                    throw new ConflictException(
                        "Powiązany bilet nie posiada daty podróży.");
                }

                if (date.Value < earliestProtectedDate)
                    continue;

                if (!ServiceCalendarHelper.IsOperating(
                        calendar, date.Value))
                {
                    throw new ConflictException(
                        "Nie można zmienić kalendarza. " +
                        "Istnieją zakupione bilety na dzień " +
                        $"{date.Value:dd.MM.yyyy}.");
                }
            }
        }

        // Sprawdzenie wszystkich powiązanych realizacji.
        await UpdateRealizationsAsync(
            trip,
            calendar,
            request,
            timesChanged,
            calendarChanged,
            now,
            ct);

        // Zapis nowych godzin.
        if (timesChanged)
        {
            foreach (var stopTime in request.StopTimes)
            {
                if (existingTimes.TryGetValue(
                    stopTime.RouteStopId,
                    out var existing))
                {
                    existing.ArrivalTime =
                        stopTime.ArrivalTime;

                    existing.DepartureTime =
                        stopTime.DepartureTime;
                }
                else
                {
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
        }

        trip.ServiceCalendarId = request.ServiceCalendarId;
    }

    private async Task UpdateRealizationsAsync(
        ScheduledTrip scheduledTrip,
        ServiceCalendar calendar,
        UpdateScheduledTripCommand request,
        bool timesChanged,
        bool calendarChanged,
        DateTime now,
        CancellationToken ct)
    {
        var realizations = await context.Trips
            .Include(t => t.Vehicle)
            .Include(t => t.Driver)
            .Include(t => t.PlannedStopTimes)
            .Where(t => t.ScheduledTripId == scheduledTrip.Id)
            .ToListAsync(ct);

        if (realizations.Count == 0)
            return;

        var newDeparture = request.StopTimes
            .Min(st => st.DepartureTime);

        var newArrival = request.StopTimes
            .Max(st => st.ArrivalTime);

        if (newArrival <= newDeparture)
        {
            throw new ConflictException(
                "Nieprawidłowa długość kursu.");
        }

        var newTimes = request.StopTimes
            .ToDictionary(st => st.RouteStopId);

        var realizationsToUpdate = new List<Trip>();

        foreach (var realization in realizations)
        {
            // Historyczne realizacje pozostają bez zmian.
            if (realization.Status == TripStatus.Completed ||
                realization.Status == TripStatus.Cancelled)
            {
                continue;
            }

            // Ochrona kalendarza aktywnych realizacji.
            if (calendarChanged &&
                !ServiceCalendarHelper.IsOperating(
                    calendar, realization.Date))
            {
                throw new ConflictException(
                    $"Realizacja #{realization.Id} nie będzie " +
                    "obowiązywała według nowego kalendarza.");
            }

            if (!timesChanged)
                continue;

            // Blokada zmiany godzin rozpoczętej realizacji.
            if (realization.Status == TripStatus.InProgress ||
                realization.ActualStartAt.HasValue ||
                realization.ActualEndAt.HasValue)
            {
                throw new ConflictException(
                    $"Realizacja #{realization.Id} " +
                    "została już rozpoczęta.");
            }

            if (!realization.IsActive ||
                realization.Status != TripStatus.Scheduled)
            {
                throw new ConflictException(
                    "Realizacja posiada nieprawidłowy status.");
            }

            if (realization.Date >
                DateOnly.MaxValue.AddDays(-2))
            {
                throw new ConflictException(
                    "Nieprawidłowa data realizacji.");
            }

            if (realization.PlannedStopTimes.Count < 2 ||
                realization.PlannedStopTimes.Count != newTimes.Count ||
                realization.PlannedStopTimes.Any(st =>
                    !newTimes.ContainsKey(st.RouteStopId)))
            {
                throw new ConflictException(
                    $"Realizacja #{realization.Id} posiada " +
                    "niekompletny rozkład.");
            }

            var oldStartAt = TicketJourneyTime.GetJourneyTime(
                realization.Date,
                realization.PlannedStopTimes.Min(
                    st => st.PlannedDepartureTime));

            // Nie zmieniamy przeterminowanych realizacji.
            if (oldStartAt <= now)
            {
                throw new ConflictException(
                    $"Realizacja #{realization.Id} jest przeterminowana. " +
                    "Najpierw rozstrzygnij jej status.");
            }

            var newStartAt = TicketJourneyTime.GetJourneyTime(
                realization.Date, newDeparture);

            if (newStartAt <= now)
            {
                throw new ConflictException(
                    $"Nowa godzina realizacji #{realization.Id} " +
                    "przypada w przeszłości.");
            }

            if (!realization.Vehicle.IsActive ||
                !realization.Driver.IsActive ||
                realization.Driver.Role != UserRole.Driver)
            {
                throw new ConflictException(
                    $"Pojazd lub kierowca realizacji " +
                    $"#{realization.Id} jest niedostępny.");
            }

            if (!ServiceCalendarHelper.IsOperating(
                    calendar, realization.Date))
            {
                throw new ConflictException(
                    "Kurs nie obowiązuje w dniu realizacji.");
            }

            realizationsToUpdate.Add(realization);
        }

        var updatedTripIds = realizationsToUpdate
            .Select(t => t.Id)
            .ToHashSet();

        // Najpierw sprawdzamy wszystkie konflikty.
        foreach (var realization in realizationsToUpdate)
        {
            var newStartAt = TicketJourneyTime.GetJourneyTime(
                realization.Date, newDeparture);

            var newEndAt = TicketJourneyTime.GetJourneyTime(
                realization.Date, newArrival);

            await ValidateAssignmentConflictsAsync(
                realization,
                updatedTripIds,
                newDeparture,
                newArrival,
                newStartAt,
                newEndAt,
                ct);
        }

        // Dopiero po poprawnej walidacji aktualizujemy godziny.
        foreach (var realization in realizationsToUpdate)
        {
            foreach (var plannedTime in realization.PlannedStopTimes)
            {
                var newTime = newTimes[plannedTime.RouteStopId];

                plannedTime.PlannedArrivalTime =
                    newTime.ArrivalTime;

                plannedTime.PlannedDepartureTime =
                    newTime.DepartureTime;
            }
        }
    }

    private async Task ValidateAssignmentConflictsAsync(
        Trip realization,
        HashSet<int> updatedTripIds,
        TimeSpan newDeparture,
        TimeSpan newArrival,
        DateTime newStartAt,
        DateTime newEndAt,
        CancellationToken ct)
    {
        var fromDate = DateOnly.FromDayNumber(
            Math.Max(
                DateOnly.MinValue.DayNumber,
                realization.Date.DayNumber - 2));

        var toDate = DateOnly.FromDayNumber(
            Math.Min(
                DateOnly.MaxValue.DayNumber,
                realization.Date.DayNumber + 2));

        var otherTrips = await context.Trips
            .AsNoTracking()
            .Include(t => t.PlannedStopTimes)
            .Where(t =>
                t.Id != realization.Id &&
                t.IsActive &&

                (t.Status == TripStatus.Scheduled ||
                t.Status == TripStatus.InProgress) &&

                t.Date >= fromDate &&
                t.Date <= toDate &&

                (t.VehicleId == realization.VehicleId ||
                t.DriverId == realization.DriverId))
            .ToListAsync(ct);

        foreach (var other in otherTrips)
        {
            TimeSpan departure;
            TimeSpan arrival;

            if (updatedTripIds.Contains(other.Id))
            {
                // Realizacja również otrzyma nowy rozkład.
                departure = newDeparture;
                arrival = newArrival;
            }
            else
            {
                // Korzystamy z zapisanych godzin realizacji.
                var times = other.PlannedStopTimes;

                if (times.Count < 2)
                {
                    throw new ConflictException(
                        $"Realizacja #{other.Id} posiada " +
                        "niekompletny rozkład.");
                }

                departure = times.Min(
                    st => st.PlannedDepartureTime);

                arrival = times.Max(
                    st => st.PlannedArrivalTime);
            }

            if (departure < TimeSpan.Zero ||
                arrival <= departure ||
                arrival >= TimeSpan.FromHours(48) ||
                other.Date > DateOnly.MaxValue.AddDays(-2))
            {
                throw new ConflictException(
                    $"Realizacja #{other.Id} posiada " +
                    "nieprawidłowe godziny.");
            }

            var otherStartAt =
                TicketJourneyTime.GetJourneyTime(
                    other.Date, departure);

            var otherEndAt =
                TicketJourneyTime.GetJourneyTime(
                    other.Date, arrival);

            var overlaps =
                newStartAt < otherEndAt &&
                newEndAt > otherStartAt;

            if (!overlaps)
                continue;

            if (other.VehicleId == realization.VehicleId)
            {
                throw new ConflictException(
                    "Zmiana godzin powoduje konflikt pojazdu. " +
                    $"Realizacje #{realization.Id} i #{other.Id}.");
            }

            if (other.DriverId == realization.DriverId)
            {
                throw new ConflictException(
                    "Zmiana godzin powoduje konflikt kierowcy. " +
                    $"Realizacje #{realization.Id} i #{other.Id}.");
            }
        }
    }
}