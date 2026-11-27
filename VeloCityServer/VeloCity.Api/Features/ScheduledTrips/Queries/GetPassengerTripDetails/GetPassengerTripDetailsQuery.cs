using MediatR;
using VeloCity.Api.Features.ScheduledTrips.DTOs;

namespace VeloCity.Api.Features.ScheduledTrips
    .Queries.GetPassengerTripDetails;

public record GetPassengerTripDetailsQuery(
    int ScheduledTripId,
    DateOnly ServiceDate
) : IRequest<PassengerTripDetailsDto>;