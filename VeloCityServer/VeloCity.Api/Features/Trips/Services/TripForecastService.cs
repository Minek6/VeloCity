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

    public static int? GetForecastDelayMinutes(Trip trip)
    {
        var lastDelay = GetLastDelayMinutes(trip);

        if (!lastDelay.HasValue)
            return null;

        var nextAction = TripStopProgress.GetNextAction(
            trip.PlannedStopTimes);

        if (!nextAction.HasValue)
            return null;

        return lastDelay.Value;
    }

    public static DateTime? EstimateTime(
        DateTime plannedAt,
        DateTime? actualAt,
        int? forecastDelayMinutes,
        DateTime now)
    {
        if (actualAt.HasValue ||
            !forecastDelayMinutes.HasValue)
        {
            return null;
        }

        var estimatedAt = plannedAt.AddMinutes(
            forecastDelayMinutes.Value);

        if (estimatedAt <= now)
        {
            return null;
        }

        return estimatedAt;
    }
}