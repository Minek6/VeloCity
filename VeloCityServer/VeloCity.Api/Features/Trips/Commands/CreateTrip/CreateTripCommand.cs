using MediatR;

namespace VeloCity.Api.Features.Trips.Commands.CreateTrip;

public record CreateTripCommand(
    int ScheduledTripId,
    int VehicleId,
    int DriverId,
    DateOnly Date,
    int ChangedByUserId
) : IRequest<int>;