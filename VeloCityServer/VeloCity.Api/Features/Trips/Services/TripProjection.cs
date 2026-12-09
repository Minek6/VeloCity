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

            t.ScheduledTrip.Route.LineId,
            t.ScheduledTrip.Route.Line.Name,

            t.ScheduledTrip.RouteId,
            t.ScheduledTrip.Route.Name,

            t.VehicleId,
            t.Vehicle.SideNumber,

            t.DriverId,
            t.Driver.Name + " " + t.Driver.Surname,

            t.Date,
            t.Status.ToString(),
            t.IsActive,

            t.PlannedStopTimes
                .Select(st => (TimeSpan?)st.PlannedDepartureTime)
                .Min(),

            t.PlannedStopTimes
                .Select(st => (TimeSpan?)st.PlannedArrivalTime)
                .Max(),

            t.ActualStartAt,
            t.ActualEndAt
        ));
    }
}