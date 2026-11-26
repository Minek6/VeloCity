using MediatR;
using VeloCity.Api.Features.Stops.DTOs;

namespace VeloCity.Api.Features.Stops.Queries.GetStopArrivals;

public record GetStopArrivalsQuery(
    int StopId
) : IRequest<List<StopArrivalDto>>;