using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.ServiceCalendars
    .Commands.UpdateServiceCalendar;

public class UpdateServiceCalendarHandler(
    ApplicationDbContext context)
    : IRequestHandler<UpdateServiceCalendarCommand>
{
    public async Task Handle(
        UpdateServiceCalendarCommand request,
        CancellationToken ct)
    {
        var calendar = await context.ServiceCalendars
            .FirstOrDefaultAsync(
                c => c.Id == request.Id,
                ct);

        if (calendar is null)
        {
            throw new NotFoundException(
                "ServiceCalendar", request.Id);
        }

        // Sprawdzenie, czy zmieniają się dni lub zakres dat.
        var scheduleChanged =
            calendar.ValidFrom != request.ValidFrom ||
            calendar.ValidTo != request.ValidTo ||
            calendar.Monday != request.Monday ||
            calendar.Tuesday != request.Tuesday ||
            calendar.Wednesday != request.Wednesday ||
            calendar.Thursday != request.Thursday ||
            calendar.Friday != request.Friday ||
            calendar.Saturday != request.Saturday ||
            calendar.Sunday != request.Sunday;

        if (scheduleChanged)
        {
            var hasExecutedTrips = await context.ScheduledTrips
                .AnyAsync(st =>
                    st.ServiceCalendarId == request.Id &&
                    st.Trips.Any(),
                    ct);

            if (hasExecutedTrips)
            {
                throw new ConflictException(
                    "Nie można zmienić dni kursowania kalendarza " +
                    "posiadającego realizacje kursów.");
            }

            var scheduledTripIds = context.ScheduledTrips
                .Where(st =>
                    st.ServiceCalendarId == request.Id)
                .Select(st => st.Id);

            var hasTickets = await context.Tickets
                .AnyAsync(t =>
                    t.ScheduledTripId.HasValue &&
                    scheduledTripIds.Contains(
                        t.ScheduledTripId.Value),
                    ct);

            if (hasTickets)
            {
                throw new ConflictException(
                    "Nie można zmienić dni kursowania kalendarza, " +
                    "ponieważ istnieją powiązane bilety.");
            }
        }

        calendar.Name = request.Name.Trim();

        calendar.ValidFrom = request.ValidFrom;
        calendar.ValidTo = request.ValidTo;

        calendar.Monday = request.Monday;
        calendar.Tuesday = request.Tuesday;
        calendar.Wednesday = request.Wednesday;
        calendar.Thursday = request.Thursday;
        calendar.Friday = request.Friday;
        calendar.Saturday = request.Saturday;
        calendar.Sunday = request.Sunday;

        await context.SaveChangesAsync(ct);
    }
}