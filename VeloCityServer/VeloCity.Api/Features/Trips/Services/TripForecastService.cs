using VeloCity.Api.Features.Tickets.Services;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Services;

public static class TripForecastService
{
    public static int? GetLastDelayMinutes(Trip trip)
    {
        if (trip.Status != TripStatus.InProgress)
            return null;

        var stops = trip.PlannedStopTimes
            .OrderByDescending(st => st.Sequence);

        foreach (var stop in stops)
        {
            var actual = stop.ActualStopTime;

            if (actual?.ActualDepartureAt != null)
            {
                return TripDelayCalculator.CalculateMinutes(
                    trip.Date,
                    stop.PlannedDepartureTime,
                    actual.ActualDepartureAt);
            }

            if (actual?.ActualArrivalAt != null)
            {
                return TripDelayCalculator.CalculateMinutes(
                    trip.Date,
                    stop.PlannedArrivalTime,
                    actual.ActualArrivalAt);
            }
        }

        return null;
    }

    public static int? GetForecastDelayMinutes(
        Trip trip,
        DateTime now)
    {
        var lastDelay = GetLastDelayMinutes(trip);

        if (!lastDelay.HasValue)
            return null;

        var delay = Math.Max(0, lastDelay.Value);

        var nextAction = TripStopProgress.GetNextAction(
            trip.PlannedStopTimes);

        if (!nextAction.HasValue)
            return null;

        var nextStop = trip.PlannedStopTimes.Single(
            st => st.RouteStopId ==
                nextAction.Value.RouteStopId);

        var plannedTime =
            nextAction.Value.Event == TripStopEvent.Arrival
                ? nextStop.PlannedArrivalTime
                : nextStop.PlannedDepartureTime;

        var estimatedAt = TicketJourneyTime
            .GetJourneyTime(trip.Date, plannedTime)
            .AddMinutes(delay);

        if (estimatedAt <= now)
            return null;

        return delay;
    }

    public static DateTime? EstimateTime(
        DateTime plannedAt,
        DateTime? actualAt,
        int? forecastDelayMinutes)
    {
        if (actualAt.HasValue ||
            !forecastDelayMinutes.HasValue)
        {
            return null;
        }

        return plannedAt.AddMinutes(
            forecastDelayMinutes.Value);
    }
}