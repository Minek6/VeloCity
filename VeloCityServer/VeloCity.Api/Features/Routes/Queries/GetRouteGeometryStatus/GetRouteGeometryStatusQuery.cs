using MediatR;
using VeloCity.Api.Features.Routes.DTOs;

namespace VeloCity.Api.Features.Routes.Queries
    .GetRouteGeometryStatus;

public record GetRouteGeometryStatusQuery(
    int RouteId
) : IRequest<RouteGeometryStatusDto>;