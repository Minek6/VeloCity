using MediatR;
using VeloCity.Api.Features.Routes.DTOs;

namespace VeloCity.Api.Features.Routes.Queries
    .GetRouteGeometry;

public record GetRouteGeometryQuery(
    int RouteId
) : IRequest<RouteGeometryDto>;