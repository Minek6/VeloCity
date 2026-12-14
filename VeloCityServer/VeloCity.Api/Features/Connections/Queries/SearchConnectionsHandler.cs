using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Features.Connections.DTOs;
using VeloCity.Api.Features.Trips.Services;
using VeloCity.Api.Features.Tickets.Services;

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

        var now = TicketJourneyTime.GetWarsawNow();

        var currentDay = await SearchDayAsync(
            request,
            request.Date,
            time,
            TimeSpan.FromHours(24),
            now,
            ct);

        var previousDay = await SearchDayAsync(
            request,
            request.Date.AddDays(-1),
            TimeSpan.FromHours(24) + time,
            TimeSpan.FromHours(48),
            now,
            ct);

        return currentDay
            .Concat(previousDay)
            .OrderBy(c => c.DepartureAt < now
                ? now
                : c.DepartureAt)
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
        DateTime now,
        CancellationToken ct)
    {
        var midnight = serviceDate.ToDateTime(
            TimeOnly.MinValue);

        var currentTime = now - midnight;

        var includeOverdue =
            currentTime >= minDeparture &&
            currentTime < maxDeparture;

        var trips = context.Trips
            .AsNoTracking()
            .AvailableOn(serviceDate);

        var boardableStopIds = context.TripPlannedStopTimes
            .AsNoTracking()
            .Where(PassengerBoarding.CanBoardOn(
                serviceDate,
                now))
            .Select(st => st.Id);

        var query =
            from trip in trips

            from start in trip.PlannedStopTimes
            from end in trip.PlannedStopTimes

            where
                start.RouteStop.StopId == request.FromStopId &&

                end.RouteStop.StopId == request.ToStopId &&

                start.RouteStop.Stop.IsActive &&
                end.RouteStop.Stop.IsActive &&

                start.Sequence < end.Sequence &&

                boardableStopIds.Contains(start.Id) &&

                (
                    start.PlannedDepartureTime >= minDeparture ||

                    (
                        includeOverdue &&
                        start.PlannedDepartureTime <= currentTime
                    )
                ) &&

                start.PlannedDepartureTime < maxDeparture &&

                end.PlannedArrivalTime >=
                    start.PlannedDepartureTime

            orderby
                start.PlannedDepartureTime < currentTime
                    ? currentTime
                    : start.PlannedDepartureTime,

                end.PlannedArrivalTime,
                trip.ScheduledTripId

            select new
            {
                trip.ScheduledTripId,

                trip.ScheduledTrip.RouteId,

                LineId = trip.ScheduledTrip.Route.LineId,

                LineNumber = trip.ScheduledTrip.Route.Line.Name,

                RouteName = trip.ScheduledTrip.Route.Name,

                trip.ScheduledTrip.ExternalRunId,

                trip.ScheduledTrip.Route.ExternalVariantId,

                FromStopId = start.RouteStop.StopId,

                FromStopName = start.RouteStop.Stop.Name,

                ToStopId = end.RouteStop.StopId,

                ToStopName = end.RouteStop.Stop.Name,

                DepartureTime = start.PlannedDepartureTime,

                ArrivalTime = end.PlannedArrivalTime
            };

        var results = await query
            .Take(50)
            .ToListAsync(ct);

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
                serviceDate,
                departureAt <= now
            );

        }).ToList();
    }
}