using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.ScheduledTrips.DTOs;
using VeloCity.Api.Features.Tickets.Services;
using VeloCity.Api.Features.Routes.Services;
using VeloCity.Api.Features.Trips.Services;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.ScheduledTrips
    .Queries.GetPassengerTripDetails;

public class GetPassengerTripDetailsHandler(
    ApplicationDbContext context)
    : IRequestHandler<
        GetPassengerTripDetailsQuery,
        PassengerTripDetailsDto>
{
    public async Task<PassengerTripDetailsDto> Handle(
        GetPassengerTripDetailsQuery request,
        CancellationToken ct)
    {
        var trip = await context.Trips
            .AsNoTracking()

            .AvailableOn(request.ServiceDate)

            .Include(t => t.ScheduledTrip)
                .ThenInclude(st => st.Route)
                    .ThenInclude(r => r.Line)

            .Include(t => t.ScheduledTrip)
                .ThenInclude(st => st.Route)
                    .ThenInclude(r => r.RouteStops)
                        .ThenInclude(rs => rs.Stop)

            .Include(t => t.PlannedStopTimes)
                .ThenInclude(st => st.RouteStop)
                    .ThenInclude(rs => rs.Stop)

            .Include(t => t.PlannedStopTimes)
                .ThenInclude(st => st.ActualStopTime)

            .AsSplitQuery()

            .FirstOrDefaultAsync(t =>
                t.ScheduledTripId ==
                    request.ScheduledTripId,
                ct);

        if (trip is null)
        {
            throw new ConflictException(
                "Kurs nie jest dostępny " +
                "w wybranym dniu.");
        }

        var route = trip.ScheduledTrip.Route;

        var now = TicketJourneyTime.GetWarsawNow();

        var lastDelay =
            TripForecastService.GetLastDelayMinutes(trip);

        var forecastDelay =
            TripForecastService.GetForecastDelayMinutes(trip);

        var boardableStopIds = await context.TripPlannedStopTimes
            .AsNoTracking()
            .Where(st => st.TripId == trip.Id)
            .Where(PassengerBoarding.CanBoardOn(
                trip.Date,
                now))
            .Select(st => st.Id)
            .ToListAsync(ct);

        var boardableStops = boardableStopIds.ToHashSet();

        var stopTimes = trip.PlannedStopTimes
            .OrderBy(st => st.Sequence)
            .ToList();

        var stops = stopTimes.Select((st, index) =>
        {
            var arrivalAt =
                TicketJourneyTime.GetJourneyTime(
                    trip.Date,
                    st.PlannedArrivalTime);

            var departureAt =
                TicketJourneyTime.GetJourneyTime(
                    trip.Date,
                    st.PlannedDepartureTime);

            return new PassengerTripStopDto(
                st.RouteStopId,
                st.RouteStop.StopId,
                st.RouteStop.Stop.Name,
                st.Sequence,
                st.RouteStop.Stop.Latitude,
                st.RouteStop.Stop.Longitude,
                st.RouteStop.Stop.IsActive,
                arrivalAt,
                departureAt,

                boardableStops.Contains(st.Id),

                st.ActualStopTime?.ActualArrivalAt,

                st.ActualStopTime?.ActualDepartureAt,

                TripDelayCalculator.CalculateMinutes(
                    trip.Date,
                    st.PlannedArrivalTime,
                    st.ActualStopTime?.ActualArrivalAt),

                TripDelayCalculator.CalculateMinutes(
                    trip.Date,
                    st.PlannedDepartureTime,
                    st.ActualStopTime?.ActualDepartureAt),

                index == 0
                    ? null
                    : TripForecastService.EstimateTime(
                        arrivalAt,
                        st.ActualStopTime?.ActualArrivalAt,
                        forecastDelay,
                        now),

                index == stopTimes.Count - 1
                    ? null
                    : TripForecastService.EstimateTime(
                        departureAt,
                        st.ActualStopTime?.ActualDepartureAt,
                        forecastDelay,
                        now)
            );

        }).ToList();

        var geometry = RouteGeometryHelper
            .GetSavedGeometry(route);

        // Sprawdzenie zgodności geometrii
        // z kolejnością przystanków realizacji.

        var routeStopIds = route.RouteStops
            .OrderBy(rs => rs.Sequence)
            .Select(rs => rs.Id);

        var plannedStopIds = stopTimes
            .Select(st => st.RouteStopId);

        if (!routeStopIds.SequenceEqual(plannedStopIds))
        {
            geometry = null;
        }

        return new PassengerTripDetailsDto(
            trip.ScheduledTripId,
            route.Id,
            route.LineId,
            route.Line.Name,
            route.Name,
            trip.Date,
            true,
            stops,
            geometry,
            trip.Status.ToString(),
            lastDelay
        );
    }
}