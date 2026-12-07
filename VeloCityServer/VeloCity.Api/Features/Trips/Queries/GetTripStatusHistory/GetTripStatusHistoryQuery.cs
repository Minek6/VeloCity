using MediatR;
using VeloCity.Api.Features.Trips.DTOs;

namespace VeloCity.Api.Features.Trips.Queries.GetTripStatusHistory;

public record GetTripStatusHistoryQuery(
    int TripId
) : IRequest<List<TripStatusHistoryDto>>;