
using MediatR;

namespace VeloCity.Api.Features.Routes.Commands.UpdateRouteStopSequence;

public record UpdateRouteStopSequenceCommand(
    int RouteId,
    List<int> RouteStopIds
) : IRequest;
