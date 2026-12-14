using System.Linq.Expressions;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Services;

public static class PassengerBoarding
{
    public static Expression<Func<TripPlannedStopTime, bool>>
        CanBoardOn(DateOnly serviceDate, DateTime now)
    {
        var midnight = serviceDate
            .ToDateTime(TimeOnly.MinValue);

        var currentTime = now - midnight;

        return stop =>
            stop.Trip.Date == serviceDate &&

            stop.Trip.IsActive &&

            stop.RouteStop.Stop.IsActive &&

            // Nie można rozpocząć podróży
            // na przystanku końcowym.
            stop.Trip.PlannedStopTimes.Any(next =>
                next.Sequence > stop.Sequence) &&

            // Autobus nie może już mieć
            // zarejestrowanego odjazdu.
            (stop.ActualStopTime == null ||
             stop.ActualStopTime.ActualDepartureAt == null) &&

            (
                (
                    stop.Trip.Status == TripStatus.Scheduled &&
                    stop.PlannedDepartureTime > currentTime
                )
                ||
                (
                    stop.Trip.Status == TripStatus.InProgress &&
                    stop.Trip.ActualStartAt.HasValue
                )
            );
    }
}