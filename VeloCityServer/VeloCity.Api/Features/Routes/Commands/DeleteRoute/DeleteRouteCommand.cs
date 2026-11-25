using MediatR;

namespace VeloCity.Api.Features.Routes.Commands.DeleteRoute;

public record DeleteRouteCommand(
    int RouteId
) : IRequest;