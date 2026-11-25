using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.ServiceCalendars
    .Commands.DeleteServiceCalendar;

public class DeleteServiceCalendarHandler(
    ApplicationDbContext context)
    : IRequestHandler<DeleteServiceCalendarCommand>
{
    public async Task Handle(
        DeleteServiceCalendarCommand request,
        CancellationToken ct)
    {
        var calendar = await context.ServiceCalendars
            .Include(c => c.Exceptions)
            .FirstOrDefaultAsync(
                c => c.Id == request.Id,
                ct);

        if (calendar is null)
        {
            throw new NotFoundException(
                "ServiceCalendar", request.Id);
        }

        var hasScheduledTrips = await context.ScheduledTrips
            .AnyAsync(st =>
                st.ServiceCalendarId == request.Id,
                ct);

        if (hasScheduledTrips)
        {
            throw new ConflictException(
                "Nie można usunąć kalendarza, " +
                "ponieważ jest przypisany do kursów.");
        }

        // Usunięcie wyjątków kalendarza.
        context.ServiceCalendarExceptions.RemoveRange(
            calendar.Exceptions);

        // Usunięcie kalendarza.
        context.ServiceCalendars.Remove(calendar);

        await context.SaveChangesAsync(ct);
    }
}