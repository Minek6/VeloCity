namespace VeloCity.Api.Features.ScheduledTrips.DTOs;

public record AdminScheduledTripDto(
    int Id,
    int LineId,
    string LineName,
    int RouteId,
    string RouteName,
    bool IsLineActive,
    bool IsRouteActive,
    int ServiceCalendarId,
    string CalendarName,
    DateOnly ValidFrom,
    DateOnly ValidTo,
    int StopsCount,
    int StopTimesCount,
    TimeSpan? DepartureTime,
    TimeSpan? ArrivalTime
);