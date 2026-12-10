using MediatR;
using VeloCity.Api.Features.Trips.DTOs;

namespace VeloCity.Api.Features.Trips.Queries
    .GetMyTripDetails;

public record GetMyTripDetailsQuery(int TripId)
    : IRequest<DriverTripDetailsDto>;