using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Features.Connections.DTOs;

namespace VeloCity.Api.Features.Connections
    .Queries.SearchConnections;

public class SearchConnectionsHandler(
    ApplicationDbContext context)
    : IRequestHandler<
        SearchConnectionsQuery,
        List<ConnectionDto>>
{
    public async Task<List<ConnectionDto>> Handle(
        SearchConnectionsQuery request,
        CancellationToken ct)
    {
        var time = request.Time.ToTimeSpan();

        // Kursy rozpoczynające się w wybranym dniu.
        var currentDay = await SearchDayAsync(
            request,
            request.Date,
            time,
            TimeSpan.FromHours(24),
            ct);

        // Kursy z poprzedniego dnia,
        // które przejeżdżają przez przystanek po północy.
        var previousDay = await SearchDayAsync(
            request,
            request.Date.AddDays(-1),
            TimeSpan.FromHours(24) + time,
            TimeSpan.FromHours(48),
            ct);

        return currentDay
            .Concat(previousDay)
            .OrderBy(c => c.DepartureAt)
            .ThenBy(c => c.ArrivalAt)
            .ThenBy(c => c.ScheduledTripId)
            .Take(50)
            .ToList();
    }

    private async Task<List<ConnectionDto>> SearchDayAsync(
        SearchConnectionsQuery request,
        DateOnly serviceDate,
        TimeSpan minDeparture,
        TimeSpan maxDeparture,
        CancellationToken ct)
    {
        var dayOfWeek = serviceDate.DayOfWeek;

        var trips = context.ScheduledTrips
            .AsNoTracking()
            .Where(st =>
                st.Route.IsActive &&
                st.Route.Line.IsActive);

        // Kalendarze i wyjątki.
        trips = trips.Where(st =>

            st.ServiceCalendar.Exceptions.Any(e =>
                e.Date == serviceDate && e.IsAdded)

            ||

            (
                st.ServiceCalendar.ValidFrom <= serviceDate &&
                st.ServiceCalendar.ValidTo >= serviceDate &&

                (
                    (dayOfWeek == DayOfWeek.Monday &&
                        st.ServiceCalendar.Monday) ||

                    (dayOfWeek == DayOfWeek.Tuesday &&
                        st.ServiceCalendar.Tuesday) ||

                    (dayOfWeek == DayOfWeek.Wednesday &&
                        st.ServiceCalendar.Wednesday) ||

                    (dayOfWeek == DayOfWeek.Thursday &&
                        st.ServiceCalendar.Thursday) ||

                    (dayOfWeek == DayOfWeek.Friday &&
                        st.ServiceCalendar.Friday) ||

                    (dayOfWeek == DayOfWeek.Saturday &&
                        st.ServiceCalendar.Saturday) ||

                    (dayOfWeek == DayOfWeek.Sunday &&
                        st.ServiceCalendar.Sunday)
                )

                &&

                !st.ServiceCalendar.Exceptions.Any(e =>
                    e.Date == serviceDate && !e.IsAdded)
            )
        );

        var query =
            from trip in trips
            from start in trip.StopTimes
            from end in trip.StopTimes

            where
                start.RouteStop.StopId == request.FromStopId &&

                end.RouteStop.StopId == request.ToStopId &&

                start.RouteStop.Stop.IsActive &&

                end.RouteStop.Stop.IsActive &&

                start.RouteStop.RouteId == trip.RouteId &&

                end.RouteStop.RouteId == trip.RouteId &&

                start.RouteStop.Sequence <
                    end.RouteStop.Sequence &&

                start.DepartureTime >= minDeparture &&

                start.DepartureTime < maxDeparture &&

                end.ArrivalTime >= start.DepartureTime

            orderby
                start.DepartureTime,
                end.ArrivalTime,
                trip.Id

            select new
            {
                ScheduledTripId = trip.Id,

                trip.RouteId,

                LineId = trip.Route.LineId,

                LineNumber = trip.Route.Line.Name,

                RouteName = trip.Route.Name,

                trip.ExternalRunId,

                trip.Route.ExternalVariantId,

                FromStopId = start.RouteStop.StopId,

                FromStopName = start.RouteStop.Stop.Name,

                ToStopId = end.RouteStop.StopId,

                ToStopName = end.RouteStop.Stop.Name,

                start.DepartureTime,

                end.ArrivalTime
            };

        var results = await query
            .Take(50)
            .ToListAsync(ct);

        var midnight = serviceDate.ToDateTime(
            TimeOnly.MinValue);

        return results.Select(c =>
        {
            var departureAt = midnight.Add(
                c.DepartureTime);

            var arrivalAt = midnight.Add(
                c.ArrivalTime);

            return new ConnectionDto(
                c.ScheduledTripId,
                c.RouteId,
                c.LineId,
                c.LineNumber,
                c.RouteName,
                c.ExternalRunId,
                c.ExternalVariantId,
                c.FromStopId,
                c.FromStopName,
                c.ToStopId,
                c.ToStopName,
                departureAt.ToString("HH:mm"),
                arrivalAt.ToString("HH:mm"),
                departureAt,
                arrivalAt,
                (c.ArrivalTime - c.DepartureTime)
                    .TotalMinutes,
                serviceDate);
        }).ToList();
    }
}