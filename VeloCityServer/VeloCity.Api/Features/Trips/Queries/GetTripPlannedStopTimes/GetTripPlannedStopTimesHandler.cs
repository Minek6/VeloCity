using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Trips.DTOs;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Trips.Queries
    .GetTripPlannedStopTimes;

public class GetTripPlannedStopTimesHandler(
    ApplicationDbContext context)
    : IRequestHandler<
        GetTripPlannedStopTimesQuery,
        List<TripPlannedStopTimeDto>>
{
    public async Task<List<TripPlannedStopTimeDto>> Handle(
        GetTripPlannedStopTimesQuery request,
        CancellationToken ct)
    {
        var exists = await context.Trips
            .AnyAsync(t => t.Id == request.TripId, ct);

        if (!exists)
        {
            throw new NotFoundException(
                "Trip", request.TripId);
        }

        return await context.TripPlannedStopTimes
            .AsNoTracking()
            .Where(t => t.TripId == request.TripId)
            .OrderBy(t => t.Sequence)
            .Select(t => new TripPlannedStopTimeDto(
                t.Id,
                t.TripId,
                t.RouteStopId,
                t.RouteStop.StopId,
                t.RouteStop.Stop.Name,
                t.Sequence,
                t.PlannedArrivalTime,
                t.PlannedDepartureTime
            ))
            .ToListAsync(ct);
    }
}