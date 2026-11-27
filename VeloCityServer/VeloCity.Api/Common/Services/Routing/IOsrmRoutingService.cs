using VeloCity.Api.Features.Routes.DTOs;

namespace VeloCity.Api.Common.Services.Routing;

public interface IOsrmRoutingService
{
    Task<List<RouteGeometrySegmentDto>> GetSegmentsAsync(
        IReadOnlyList<RouteWaypointDto> waypoints,
        CancellationToken ct);
}