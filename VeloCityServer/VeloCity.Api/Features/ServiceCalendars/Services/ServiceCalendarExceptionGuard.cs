using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.ServiceCalendars.Services;

public static class ServiceCalendarExceptionGuard
{
    public static async Task EnsureCanModifyAsync(
        ApplicationDbContext context,
        int calendarId,
        DateOnly date,
        CancellationToken ct)
    {
        var scheduledTrips = context.ScheduledTrips
            .Where(st => st.ServiceCalendarId == calendarId);

        var hasExecutedTrips = await scheduledTrips
            .AnyAsync(st =>
                st.Trips.Any(t => t.Date == date),
                ct);

        if (hasExecutedTrips)
        {
            throw new ConflictException(
                "Nie można zmienić wyjątku, ponieważ dla tej " +
                "daty istnieją realizacje kursów.");
        }

        var scheduledTripIds = scheduledTrips
            .Select(st => st.Id);

        var hasTickets = await context.Tickets
            .AnyAsync(t =>
                t.ScheduledTripId.HasValue &&
                scheduledTripIds.Contains(
                    t.ScheduledTripId.Value) &&
                t.ServiceDate == date,
                ct);

        if (hasTickets)
        {
            throw new ConflictException(
                "Nie można zmienić wyjątku, ponieważ dla tej " +
                "daty istnieją zakupione bilety.");
        }
    }
}