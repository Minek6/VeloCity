using MediatR;

namespace VeloCity.Api.Features.Routes.Commands.RemoveRouteStop;

public record RemoveRouteStopCommand(
    int RouteId,
    int RouteStopId
) : IRequest;
