using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Features.ScheduledTrips.DTOs;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.ScheduledTrips
    .Queries.GetAdminScheduledTrips;

public class GetAdminScheduledTripsHandler(
    ApplicationDbContext context)
    : IRequestHandler<
        GetAdminScheduledTripsQuery,
        List<AdminScheduledTripDto>>
{
    public async Task<List<AdminScheduledTripDto>> Handle(
        GetAdminScheduledTripsQuery request,
        CancellationToken ct)
    {
        return await context.ScheduledTrips
            .AsNoTracking()
            .OrderByDescending(st => st.Id)
            .Select(st => new AdminScheduledTripDto(
                st.Id,
                st.Route.LineId,
                st.Route.Line.Name,
                st.RouteId,
                st.Route.Name,
                st.Route.Line.IsActive,
                st.Route.IsActive,
                st.ServiceCalendarId,
                st.ServiceCalendar.Name,
                st.ServiceCalendar.ValidFrom,
                st.ServiceCalendar.ValidTo,

                st.Route.RouteStops.Count,

                st.StopTimes.Count,

                st.StopTimes
                    .OrderBy(sst => sst.RouteStop.Sequence)
                    .Select(sst => (TimeSpan?)sst.DepartureTime)
                    .FirstOrDefault(),

                st.StopTimes
                    .OrderByDescending(
                        sst => sst.RouteStop.Sequence)
                    .Select(sst => (TimeSpan?)sst.ArrivalTime)
                    .FirstOrDefault()
            ))
            .ToListAsync(ct);
    }
}