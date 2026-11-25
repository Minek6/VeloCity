using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Features.ServiceCalendars.Services;

namespace VeloCity.Api.Features.ServiceCalendars
    .Commands.DeleteServiceCalendarException;

public class DeleteServiceCalendarExceptionHandler(
    ApplicationDbContext context)
    : IRequestHandler<DeleteServiceCalendarExceptionCommand>
{
    public async Task Handle(
        DeleteServiceCalendarExceptionCommand request,
        CancellationToken ct)
    {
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

        var calendarException =
            await context.ServiceCalendarExceptions
                .FirstOrDefaultAsync(e =>
                    e.Id == request.ExceptionId &&
                    e.ServiceCalendarId ==
                        request.ServiceCalendarId,
                    ct);

        if (calendarException is null)
        {
            throw new NotFoundException(
                "ServiceCalendarException",
                request.ExceptionId);
        }

        await ServiceCalendarExceptionGuard.EnsureCanModifyAsync(
            context,
            request.ServiceCalendarId,
            calendarException.Date,
            ct);

        context.ServiceCalendarExceptions.Remove(
            calendarException);

        await context.SaveChangesAsync(ct);
    }
}