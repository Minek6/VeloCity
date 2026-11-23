using MediatR;
using VeloCity.Api.Features.Routes.DTOs;

namespace VeloCity.Api.Features.Routes.Queries.GetRouteDetails;

public record GetRouteDetailsQuery(int RouteId)
    : IRequest<RouteDetailsDto>;
