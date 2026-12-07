using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Trips.DTOs;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Trips.Queries.GetTripStatusHistory;

public class GetTripStatusHistoryHandler(
    ApplicationDbContext context)
    : IRequestHandler<
        GetTripStatusHistoryQuery,
        List<TripStatusHistoryDto>>
{
    public async Task<List<TripStatusHistoryDto>> Handle(
        GetTripStatusHistoryQuery request,
        CancellationToken ct)
    {
        var exists = await context.Trips.AnyAsync(
            t => t.Id == request.TripId, ct);

        if (!exists)
        {
            throw new NotFoundException(
                "Trip", request.TripId);
        }

        return await context.TripStatusHistory
            .AsNoTracking()
            .Where(h => h.TripId == request.TripId)
            .OrderBy(h => h.ChangedAt)
            .ThenBy(h => h.Id)
            .Select(h => new TripStatusHistoryDto(
                h.Id,
                h.TripId,

                h.PreviousStatus.HasValue
                    ? h.PreviousStatus.Value.ToString()
                    : null,

                h.NewStatus.ToString(),
                h.ChangedByUserId,

                h.ChangedByUser != null
                    ? h.ChangedByUser.Name + " " +
                      h.ChangedByUser.Surname
                    : null,

                h.ChangedAt,
                h.Reason
            ))
            .ToListAsync(ct);
    }
}