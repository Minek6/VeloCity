using VeloCity.Api.Models;
using VeloCity.Api.Features.Trips.DTOs;

namespace VeloCity.Api.Features.Trips.Services;

public static class TripProjection
{
    public static IQueryable<TripDto> ToTripDto(
        this IQueryable<Trip> query)
    {
        return query.Select(t => new TripDto(
            t.Id,
            t.ScheduledTripId,
            t.LineId,
            t.Line.Name,

            t.ScheduledTrip != null
                ? t.ScheduledTrip.RouteId
                : null,

            t.ScheduledTrip != null
                ? t.ScheduledTrip.Route.Name
                : null,

            t.VehicleId,
            t.Vehicle.SideNumber,

            t.DriverId,
            t.Driver.Name + " " + t.Driver.Surname,

            t.Date,
            t.Status.ToString(),
            t.IsActive,

            t.ScheduledTrip != null
                ? t.ScheduledTrip.StopTimes
                    .Select(st => (TimeSpan?)st.DepartureTime)
                    .Min()
                : null,

            t.ScheduledTrip != null
                ? t.ScheduledTrip.StopTimes
                    .Select(st => (TimeSpan?)st.ArrivalTime)
                    .Max()
                : null,

            t.ActualStartAt,
            t.ActualEndAt
        ));
    }
}