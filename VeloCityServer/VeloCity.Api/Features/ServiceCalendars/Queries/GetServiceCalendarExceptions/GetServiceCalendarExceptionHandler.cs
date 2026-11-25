using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.ServiceCalendars.DTOs;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.ServiceCalendars
    .Queries.GetServiceCalendarExceptions;

public class GetServiceCalendarExceptionsHandler(
    ApplicationDbContext context)
    : IRequestHandler<
        GetServiceCalendarExceptionsQuery,
        List<ServiceCalendarExceptionDto>>
{
    public async Task<List<ServiceCalendarExceptionDto>> Handle(
        GetServiceCalendarExceptionsQuery request,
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

        return await context.ServiceCalendarExceptions
            .AsNoTracking()
            .Where(e =>
                e.ServiceCalendarId ==
                request.ServiceCalendarId)
            .OrderBy(e => e.Date)
            .Select(e => new ServiceCalendarExceptionDto(
                e.Id,
                e.ServiceCalendarId,
                e.Date,
                e.IsAdded))
            .ToListAsync(ct);
    }
}