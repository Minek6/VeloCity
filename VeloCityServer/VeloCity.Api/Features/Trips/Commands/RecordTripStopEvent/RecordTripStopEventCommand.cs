using MediatR;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Commands
    .RecordTripStopEvent;

public record RecordTripStopEventCommand(
    int TripId,
    int RouteStopId,
    TripStopEvent Event
) : IRequest;