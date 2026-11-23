using MediatR;

namespace VeloCity.Api.Features.Routes.Commands.ActivateRoute;

public record ActivateRouteCommand(int RouteId) : IRequest;
