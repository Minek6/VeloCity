using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Stops.DTOs;
using VeloCity.Api.Features.Tickets.Services;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Models.Enums;
using VeloCity.Api.Features.Trips.Services;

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
            .OrderBy(a => a.ArrivalAt < now
                ? now
                : a.ArrivalAt)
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
        var midnight = serviceDate
            .ToDateTime(TimeOnly.MinValue);

        var minArrival = now - midnight;
        var maxArrival = end - midnight;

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
            from stopTime in trip.PlannedStopTimes

            let isTerminal = !trip.PlannedStopTimes.Any(st =>
                st.Sequence > stopTime.Sequence)

            where
                stopTime.RouteStop.StopId == stopId &&

                stopTime.RouteStop.Stop.IsActive &&

                stopTime.PlannedArrivalTime < maxArrival &&

                (
                    boardableStopIds.Contains(stopTime.Id)

                    ||

                    (
                        isTerminal &&

                        (
                            stopTime.ActualStopTime == null ||
                            stopTime.ActualStopTime.ActualArrivalAt == null
                        ) &&

                        (
                            stopTime.PlannedArrivalTime >= minArrival ||

                            (
                                trip.Status == TripStatus.InProgress &&
                                trip.ActualStartAt.HasValue
                            )
                        )
                    )
                )

            orderby
                stopTime.PlannedArrivalTime < minArrival
                    ? minArrival
                    : stopTime.PlannedArrivalTime,

                trip.ScheduledTripId,
                stopTime.RouteStopId

            select new
            {
                trip.ScheduledTripId,

                stopTime.RouteStopId,

                LineNumber =
                    trip.ScheduledTrip.Route.Line.Name,

                DestinationName = trip.PlannedStopTimes
                    .OrderByDescending(st => st.Sequence)
                    .Select(st => st.RouteStop.Stop.Name)
                    .FirstOrDefault(),

                IsTerminal = isTerminal,

                ArrivalTime = stopTime.PlannedArrivalTime,

                IsAtStop =
                    !isTerminal &&
                    stopTime.ActualStopTime != null &&
                    stopTime.ActualStopTime.ActualArrivalAt != null &&
                    stopTime.ActualStopTime.ActualDepartureAt == null
            };

        var results = await query
            .Take(20)
            .ToListAsync(ct);

        return results.Select(st =>
        {
            var arrivalAt = midnight.Add(st.ArrivalTime);

            int? minutes =
                st.IsAtStop || arrivalAt < now
                    ? null
                    : (int)Math.Ceiling(
                        (arrivalAt - now).TotalMinutes);

            return new StopArrivalDto(
                st.ScheduledTripId,
                st.RouteStopId,
                st.LineNumber,
                st.DestinationName ?? string.Empty,
                st.IsTerminal,
                serviceDate,
                arrivalAt,
                arrivalAt.ToString("HH:mm"),
                minutes,
                st.IsAtStop
            );

        }).ToList();
    }
}