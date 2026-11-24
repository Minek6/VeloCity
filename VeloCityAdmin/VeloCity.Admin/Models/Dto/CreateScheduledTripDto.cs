namespace VeloCity.Admin.Models.Dto;

public record CreateScheduledTripDto(
    int RouteId,
    int ServiceCalendarId,
    List<CreateScheduledStopTimeDto> StopTimes
);

public record CreateScheduledStopTimeDto(
    int RouteStopId,
    TimeSpan ArrivalTime,
    TimeSpan DepartureTime
);