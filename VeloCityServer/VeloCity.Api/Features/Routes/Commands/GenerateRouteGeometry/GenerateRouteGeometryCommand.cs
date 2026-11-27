using MediatR;
using VeloCity.Api.Features.Routes.DTOs;

namespace VeloCity.Api.Features.Routes.Commands
    .GenerateRouteGeometry;

public record GenerateRouteGeometryCommand(
    int RouteId
) : IRequest<RouteGeometryDto>;