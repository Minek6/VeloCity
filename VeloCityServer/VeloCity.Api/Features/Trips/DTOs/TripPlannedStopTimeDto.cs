namespace VeloCity.Api.Features.Trips.DTOs;

public record TripPlannedStopTimeDto(
    int Id,
    int TripId,
    int RouteStopId,
    int StopId,
    string StopName,
    int Sequence,
    TimeSpan PlannedArrivalTime,
    TimeSpan PlannedDepartureTime,
    DateTime? ActualArrivalAt,
    DateTime? ActualDepartureAt,
    int? ArrivalDelayMinutes,
    int? DepartureDelayMinutes
);