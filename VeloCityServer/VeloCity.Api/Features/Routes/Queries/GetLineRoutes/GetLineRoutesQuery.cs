using MediatR;
using VeloCity.Api.Features.Routes.DTOs;

namespace VeloCity.Api.Features.Routes.Queries.GetLineRoutes;

public record GetLineRoutesQuery(int LineId)
    : IRequest<List<RouteDto>>;
