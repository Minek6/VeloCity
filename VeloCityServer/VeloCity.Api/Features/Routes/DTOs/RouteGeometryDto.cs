namespace VeloCity.Api.Features.Routes.DTOs;

public record RouteWaypointDto(
    int RouteStopId,
    double Longitude,
    double Latitude
);

public record RouteGeometrySegmentDto(
    int FromRouteStopId,
    int ToRouteStopId,
    double DistanceMeters,
    List<double[]> Coordinates
);

public record RouteGeometryDto(
    int RouteId,
    double DistanceMeters,
    List<RouteGeometrySegmentDto> Segments
);