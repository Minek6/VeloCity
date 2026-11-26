using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Stops.DTOs;
using VeloCity.Api.Features.Tickets.Services;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Stops.Queries.GetStopArrivals;

public class GetStopArrivalsHandler(
    ApplicationDbContext context)
    : IRequestHandler<GetStopArrivalsQuery, List<StopArrivalDto>>
{
    public async Task<List<StopArrivalDto>> Handle(
        GetStopArrivalsQuery request,
        CancellationToken ct)
    {
        var stopExists = await context.Stops
            .AnyAsync(s =>
                s.Id == request.StopId &&
                s.IsActive,
                ct);

        if (!stopExists)
        {
            throw new NotFoundException(
                "Stop", request.StopId);
        }

        var now = TicketJourneyTime.GetWarsawNow();

        var today = DateOnly.FromDateTime(now);

        var end = now.AddHours(24);

        var arrivals = new List<StopArrivalDto>();

        // Uwzględniamy poprzedni dzień kursowania,
        // dzisiejszy dzień oraz jutro.
        for (var offset = -1; offset <= 1; offset++)
        {
            var serviceDate = today.AddDays(offset);

            var dailyArrivals = await GetArrivalsForDay(
                request.StopId,
                serviceDate,
                now,
                end,
                ct);

            arrivals.AddRange(dailyArrivals);
        }

        return arrivals
            .OrderBy(a => a.ArrivalAt)
            .ThenBy(a => a.ScheduledTripId)
            .Take(20)
            .ToList();
    }

    private async Task<List<StopArrivalDto>> GetArrivalsForDay(
        int stopId,
        DateOnly serviceDate,
        DateTime now,
        DateTime end,
        CancellationToken ct)
    {
        var dayOfWeek = serviceDate.DayOfWeek;

        var midnight = serviceDate
            .ToDateTime(TimeOnly.MinValue);

        var minArrival = now - midnight;
        var maxArrival = end - midnight;

        var query = context.ScheduledStopTimes
            .AsNoTracking()
            .Where(st =>
                st.RouteStop.StopId == stopId &&
                st.RouteStop.Stop.IsActive &&

                st.RouteStop.RouteId ==
                    st.ScheduledTrip.RouteId &&

                st.ScheduledTrip.Route.IsActive &&
                st.ScheduledTrip.Route.Line.IsActive &&

                st.ScheduledTrip.StopTimes.Count >= 2 &&

                st.ArrivalTime >= minArrival &&
                st.ArrivalTime < maxArrival);

        // Kalendarze oraz wyjątki kursowania.
        query = query.Where(st =>
            st.ScheduledTrip.ServiceCalendar.Exceptions
                .Any(e =>
                    e.Date == serviceDate &&
                    e.IsAdded)

            ||

            (
                st.ScheduledTrip.ServiceCalendar.ValidFrom
                    <= serviceDate &&

                st.ScheduledTrip.ServiceCalendar.ValidTo
                    >= serviceDate &&

                (
                    (dayOfWeek == DayOfWeek.Monday &&
                     st.ScheduledTrip.ServiceCalendar.Monday) ||

                    (dayOfWeek == DayOfWeek.Tuesday &&
                     st.ScheduledTrip.ServiceCalendar.Tuesday) ||

                    (dayOfWeek == DayOfWeek.Wednesday &&
                     st.ScheduledTrip.ServiceCalendar.Wednesday) ||

                    (dayOfWeek == DayOfWeek.Thursday &&
                     st.ScheduledTrip.ServiceCalendar.Thursday) ||

                    (dayOfWeek == DayOfWeek.Friday &&
                     st.ScheduledTrip.ServiceCalendar.Friday) ||

                    (dayOfWeek == DayOfWeek.Saturday &&
                     st.ScheduledTrip.ServiceCalendar.Saturday) ||

                    (dayOfWeek == DayOfWeek.Sunday &&
                     st.ScheduledTrip.ServiceCalendar.Sunday)
                )

                &&

                !st.ScheduledTrip.ServiceCalendar.Exceptions
                    .Any(e =>
                        e.Date == serviceDate &&
                        !e.IsAdded)
            ));

        var results = await query
            .OrderBy(st => st.ArrivalTime)
            .ThenBy(st => st.ScheduledTripId)
            .ThenBy(st => st.RouteStopId)
            .Select(st => new
            {
                st.ScheduledTripId,
                st.RouteStopId,

                LineNumber =
                    st.ScheduledTrip.Route.Line.Name,

                DestinationName =
                    st.ScheduledTrip.Route.RouteStops
                        .OrderByDescending(rs => rs.Sequence)
                        .Select(rs => rs.Stop.Name)
                        .FirstOrDefault(),

                IsTerminal =
                    !st.ScheduledTrip.Route.RouteStops
                        .Any(rs =>
                            rs.Sequence >
                            st.RouteStop.Sequence),

                st.ArrivalTime
            })
            .Take(20)
            .ToListAsync(ct);

        return results.Select(st =>
        {
            var arrivalAt = midnight.Add(st.ArrivalTime);

            var minutes = Math.Max(
                0,
                (int)Math.Ceiling(
                    (arrivalAt - now).TotalMinutes));

            return new StopArrivalDto(
                st.ScheduledTripId,
                st.RouteStopId,
                st.LineNumber,
                st.DestinationName ?? string.Empty,
                st.IsTerminal,
                serviceDate,
                arrivalAt,
                arrivalAt.ToString("HH:mm"),
                minutes
            );
        }).ToList();
    }
}