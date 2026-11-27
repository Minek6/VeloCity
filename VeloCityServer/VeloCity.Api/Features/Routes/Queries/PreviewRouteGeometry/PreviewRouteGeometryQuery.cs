using MediatR;
using VeloCity.Api.Features.Routes.DTOs;

namespace VeloCity.Api.Features.Routes.Queries.PreviewRouteGeometry;

public record PreviewRouteGeometryQuery(
    int RouteId
) : IRequest<RouteGeometryDto>;