using MediatR;

namespace VeloCity.Api.Features.Trips.Commands.UpdateTrip;

public record UpdateTripCommand(
    int Id,
    int VehicleId,
    int DriverId
) : IRequest;