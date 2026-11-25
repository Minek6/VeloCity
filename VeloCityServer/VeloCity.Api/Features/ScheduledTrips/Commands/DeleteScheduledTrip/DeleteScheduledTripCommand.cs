using MediatR;

namespace VeloCity.Api.Features.ScheduledTrips
    .Commands.DeleteScheduledTrip;

public record DeleteScheduledTripCommand(
    int Id
) : IRequest;