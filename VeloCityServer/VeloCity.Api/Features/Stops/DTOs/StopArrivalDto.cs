namespace VeloCity.Api.Features.Stops.DTOs;

public record StopArrivalDto(
    int ScheduledTripId,
    int RouteStopId,
    string LineNumber,
    string DestinationName,
    bool IsTerminal,
    DateOnly ServiceDate,
    DateTime ArrivalAt,
    string ArrivalTime,
    int? MinutesUntilArrival,
    bool IsAtStop
);