using VeloCity.Api.Models;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Services;

public static class TripStopProgress
{
    public static (
        int RouteStopId,
        TripStopEvent Event
    )? GetNextAction(
        IEnumerable<TripPlannedStopTime> plannedStops)
    {
        var stops = plannedStops
            .OrderBy(st => st.Sequence)
            .ToList();

        for (var i = 0; i < stops.Count; i++)
        {
            var stop = stops[i];

            var isFirst = i == 0;
            var isLast = i == stops.Count - 1;

            var actual = stop.ActualStopTime;

            if (!isFirst &&
                actual?.ActualArrivalAt == null)
            {
                return (
                    stop.RouteStopId,
                    TripStopEvent.Arrival
                );
            }

            if (!isLast &&
                actual?.ActualDepartureAt == null)
            {
                return (
                    stop.RouteStopId,
                    TripStopEvent.Departure
                );
            }
        }

        return null;
    }
}