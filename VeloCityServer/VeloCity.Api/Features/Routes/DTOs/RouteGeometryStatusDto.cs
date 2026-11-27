namespace VeloCity.Api.Features.Routes.DTOs;

public record RouteGeometryStatusDto(
    int RouteId,
    string Status,
    DateTime? GeneratedAt,
    bool CanGenerate,
    List<RouteWaypointDto> Waypoints,
    RouteGeometryDto? Geometry
);