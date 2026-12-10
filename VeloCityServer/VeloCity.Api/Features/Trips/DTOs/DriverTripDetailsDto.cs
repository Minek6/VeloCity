using VeloCity.Api.Features.Routes.DTOs;

namespace VeloCity.Api.Features.Trips.DTOs;

public record DriverTripDetailsDto(
    TripDto Trip,
    List<DriverTripStopDto> Stops,
    RouteGeometryDto? Geometry
);

public record DriverTripStopDto(
    int RouteStopId,
    int StopId,
    string StopName,
    int Sequence,
    double Latitude,
    double Longitude,
    bool IsActive,
    DateTime ArrivalAt,
    DateTime DepartureAt
);