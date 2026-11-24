using MediatR;

namespace VeloCity.Api.Features.Routes.Commands.UpdateRoute;

public record UpdateRouteCommand(
    int RouteId,
    string Name,
    int Direction
) : IRequest;