using MediatR;

namespace VeloCity.Api.Features.Routes.Commands.DeactivateRoute;

public record DeactivateRouteCommand(int RouteId) : IRequest;
