using MediatR;
using VeloCity.Api.Features.Trips.DTOs;

namespace VeloCity.Api.Features.Trips.Queries
    .GetTripPlannedStopTimes;

public record GetTripPlannedStopTimesQuery(
    int TripId
) : IRequest<List<TripPlannedStopTimeDto>>;