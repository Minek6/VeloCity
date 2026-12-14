using VeloCity.Api.Features.Routes.DTOs;

namespace VeloCity.Api.Features.ScheduledTrips.DTOs;

public record PassengerTripDetailsDto(
    int ScheduledTripId,
    int RouteId,
    int LineId,
    string LineNumber,
    string RouteName,
    DateOnly ServiceDate,
    bool IsComplete,
    List<PassengerTripStopDto> Stops,
    RouteGeometryDto? Geometry,
    string TripStatus,
    int? LastRecordedDelayMinutes = null
);

public record PassengerTripStopDto(
    int RouteStopId,
    int StopId,
    string StopName,
    int Sequence,
    double Latitude,
    double Longitude,
    bool IsActive,
    DateTime ArrivalAt,
    DateTime DepartureAt,
    bool CanBoard,
    DateTime? ActualArrivalAt,
    DateTime? ActualDepartureAt,
    int? ArrivalDelayMinutes,
    int? DepartureDelayMinutes,
    DateTime? EstimatedArrivalAt = null,
    DateTime? EstimatedDepartureAt = null
);