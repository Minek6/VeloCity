namespace VeloCity.Admin.Models.Dto;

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

public record RouteGeometryStatusDto(
    int RouteId,
    string Status,
    DateTime? GeneratedAt,
    bool CanGenerate,
    List<RouteWaypointDto> Waypoints,
    RouteGeometryDto? Geometry
);