using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Routes.DTOs;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Routes.Queries.GetLineRoutes;

public class GetLineRoutesHandler(
    ApplicationDbContext context)
    : IRequestHandler<GetLineRoutesQuery, List<RouteDto>>
{
    public async Task<List<RouteDto>> Handle(
        GetLineRoutesQuery request,
        CancellationToken ct)
    {
        var lineExists = await context.Lines
            .AnyAsync(l => l.Id == request.LineId, ct);

        if (!lineExists)
        {
            throw new NotFoundException(
                "Line", request.LineId);
        }

        return await context.Routes
            .AsNoTracking()
            .Where(r => r.LineId == request.LineId)
            .OrderBy(r => r.Direction)
            .ThenBy(r => r.Id)
            .Select(r => new RouteDto(
                r.Id,
                r.LineId,
                r.Name,
                r.Direction,
                r.ExternalVariantId,
                r.IsActive,
                r.RouteStops.Count()
            ))
            .ToListAsync(ct);
    }
}
