using VeloCity.Api.Models;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Services;

public static class PassengerTripQuery
{
    public static IQueryable<Trip> AvailableOn(
        this IQueryable<Trip> query,
        DateOnly serviceDate)
    {
        var day = serviceDate.DayOfWeek;

        return query.Where(t =>
            t.Date == serviceDate &&
            t.IsActive &&

            (t.Status == TripStatus.Scheduled ||
             t.Status == TripStatus.InProgress) &&

            t.ScheduledTrip.Route.IsActive &&
            t.ScheduledTrip.Route.Line.IsActive &&

            t.PlannedStopTimes.Count >= 2 &&

            t.PlannedStopTimes.Count ==
                t.ScheduledTrip.Route.RouteStops.Count &&

            !t.ScheduledTrip.Route.RouteStops.Any(rs =>
                !t.PlannedStopTimes.Any(p =>
                    p.RouteStopId == rs.Id)) &&

            (
                t.ScheduledTrip.ServiceCalendar.Exceptions
                    .Any(e =>
                        e.Date == serviceDate &&
                        e.IsAdded)

                ||

                (
                    t.ScheduledTrip.ServiceCalendar.ValidFrom
                        <= serviceDate &&

                    t.ScheduledTrip.ServiceCalendar.ValidTo
                        >= serviceDate &&

                    (
                        (day == DayOfWeek.Monday &&
                         t.ScheduledTrip.ServiceCalendar.Monday) ||

                        (day == DayOfWeek.Tuesday &&
                         t.ScheduledTrip.ServiceCalendar.Tuesday) ||

                        (day == DayOfWeek.Wednesday &&
                         t.ScheduledTrip.ServiceCalendar.Wednesday) ||

                        (day == DayOfWeek.Thursday &&
                         t.ScheduledTrip.ServiceCalendar.Thursday) ||

                        (day == DayOfWeek.Friday &&
                         t.ScheduledTrip.ServiceCalendar.Friday) ||

                        (day == DayOfWeek.Saturday &&
                         t.ScheduledTrip.ServiceCalendar.Saturday) ||

                        (day == DayOfWeek.Sunday &&
                         t.ScheduledTrip.ServiceCalendar.Sunday)
                    )

                    &&

                    !t.ScheduledTrip.ServiceCalendar.Exceptions
                        .Any(e =>
                            e.Date == serviceDate &&
                            !e.IsAdded)
                )
            ));
    }
}