using MediatR;
using VeloCity.Api.Features.ScheduledTrips.DTOs;

namespace VeloCity.Api.Features.ScheduledTrips
    .Queries.GetAdminScheduledTrips;

public record GetAdminScheduledTripsQuery
    : IRequest<List<AdminScheduledTripDto>>;