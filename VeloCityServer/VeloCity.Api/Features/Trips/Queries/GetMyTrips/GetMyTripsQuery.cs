using MediatR;
using VeloCity.Api.Features.Trips.DTOs;

namespace VeloCity.Api.Features.Trips.Queries.GetMyTrips;

public record GetMyTripsQuery()
    : IRequest<List<TripDto>>;