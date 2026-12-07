using MediatR;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Commands.ChangeTripStatus;

public record ChangeTripStatusCommand(
    int TripId,
    TripStatus NewStatus,
    int ChangedByUserId,
    string? Reason = null
) : IRequest;