using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.ServiceCalendars.Services;
using VeloCity.Api.Features.Tickets.Services;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Services;

public static class TripAssignmentValidator
{
    public static async Task<ScheduledTrip> ValidateAsync(
        ApplicationDbContext context,
        int scheduledTripId,
        int vehicleId,
        int driverId,
        DateOnly date,
        int? excludedTripId,
        CancellationToken ct)
    {
        var now = TicketJourneyTime.GetWarsawNow();

        if (date < DateOnly.FromDateTime(now) ||
            date > DateOnly.MaxValue.AddDays(-2))
        {
            throw new ConflictException(
                "Nieprawidłowa data realizacji kursu.");
        }

        var scheduledTrip = await context.ScheduledTrips
            .AsNoTracking()
            .Include(st => st.Route)
                .ThenInclude(r => r.Line)
            .Include(st => st.Route)
                .ThenInclude(r => r.RouteStops)
            .Include(st => st.ServiceCalendar)
                .ThenInclude(sc => sc.Exceptions)
            .Include(st => st.StopTimes)
            .FirstOrDefaultAsync(
                st => st.Id == scheduledTripId,
                ct)

            ?? throw new NotFoundException(
                "ScheduledTrip", scheduledTripId);

        if (!scheduledTrip.Route.IsActive ||
            !scheduledTrip.Route.Line.IsActive)
        {
            throw new ConflictException(
                "Linia lub wariant trasy jest nieaktywny.");
        }

        if (!ServiceCalendarHelper.IsOperating(
            scheduledTrip.ServiceCalendar, date))
        {
            throw new ConflictException(
                "Kurs nie obowiązuje w wybranym dniu.");
        }

        var routeStopIds = scheduledTrip.Route.RouteStops
            .Select(rs => rs.Id)
            .ToHashSet();

        if (routeStopIds.Count < 2 ||
            scheduledTrip.StopTimes.Count != routeStopIds.Count ||
            !routeStopIds.SetEquals(
                scheduledTrip.StopTimes.Select(
                    st => st.RouteStopId)))
        {
            throw new ConflictException(
                "Kurs nie posiada kompletnego rozkładu.");
        }

        var startAt = TicketJourneyTime.GetJourneyTime(
            date,
            scheduledTrip.StopTimes.Min(
                st => st.DepartureTime));

        var endAt = TicketJourneyTime.GetJourneyTime(
            date,
            scheduledTrip.StopTimes.Max(
                st => st.ArrivalTime));

        if (startAt <= now || endAt <= startAt)
        {
            throw new ConflictException(
                "Minęła planowana godzina rozpoczęcia " +
                "kursu lub czasy przejazdu są nieprawidłowe.");
        }

        var vehicle = await context.Vehicles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                v => v.Id == vehicleId,
                ct)

            ?? throw new NotFoundException(
                "Vehicle", vehicleId);

        if (!vehicle.IsActive)
        {
            throw new ConflictException(
                "Pojazd jest nieaktywny.");
        }

        var driver = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.Id == driverId,
                ct)

            ?? throw new NotFoundException(
                "User", driverId);

        if (!driver.IsActive ||
            driver.Role != UserRole.Driver)
        {
            throw new ConflictException(
                "Użytkownik nie jest aktywnym kierowcą.");
        }

        var fromDate = date.AddDays(-2);
        var toDate = date.AddDays(2);

        var query = context.Trips
            .AsNoTracking()
            .Where(t =>
                t.IsActive &&
                t.Status != TripStatus.Cancelled &&
                t.ScheduledTripId != null &&
                t.Date >= fromDate &&
                t.Date <= toDate &&
                (t.VehicleId == vehicleId ||
                 t.DriverId == driverId));

        if (excludedTripId.HasValue)
        {
            query = query.Where(
                t => t.Id != excludedTripId.Value);
        }

        var assignedTrips = await query
            .Include(t => t.ScheduledTrip!)
                .ThenInclude(st => st.StopTimes)
            .ToListAsync(ct);

        foreach (var assignedTrip in assignedTrips)
        {
            var times =
                assignedTrip.ScheduledTrip!.StopTimes;

            if (times.Count < 2)
            {
                throw new ConflictException(
                    "Istniejący przydział posiada " +
                    "niekompletny rozkład.");
            }

            var assignedStart =
                TicketJourneyTime.GetJourneyTime(
                    assignedTrip.Date,
                    times.Min(st => st.DepartureTime));

            var assignedEnd =
                TicketJourneyTime.GetJourneyTime(
                    assignedTrip.Date,
                    times.Max(st => st.ArrivalTime));

            var overlaps =
                startAt < assignedEnd &&
                endAt > assignedStart;

            if (!overlaps)
                continue;

            if (assignedTrip.VehicleId == vehicleId)
            {
                throw new ConflictException(
                    "Pojazd jest już przypisany " +
                    "do innego kursu w tym czasie.");
            }

            if (assignedTrip.DriverId == driverId)
            {
                throw new ConflictException(
                    "Kierowca jest już przypisany " +
                    "do innego kursu w tym czasie.");
            }
        }

        return scheduledTrip;
    }
}