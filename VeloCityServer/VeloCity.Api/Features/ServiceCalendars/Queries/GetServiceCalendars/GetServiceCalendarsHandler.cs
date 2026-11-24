using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Features.ServiceCalendars.DTOs;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.ServiceCalendars
    .Queries.GetServiceCalendars;

public class GetServiceCalendarsHandler(
    ApplicationDbContext context)
    : IRequestHandler<
        GetServiceCalendarsQuery,
        List<ServiceCalendarDto>>
{
    public async Task<List<ServiceCalendarDto>> Handle(
        GetServiceCalendarsQuery request,
        CancellationToken ct)
    {
        return await context.ServiceCalendars
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Select(c => new ServiceCalendarDto(
                c.Id,
                c.Name,
                c.ValidFrom,
                c.ValidTo,
                c.Monday,
                c.Tuesday,
                c.Wednesday,
                c.Thursday,
                c.Friday,
                c.Saturday,
                c.Sunday
            ))
            .ToListAsync(ct);
    }
}