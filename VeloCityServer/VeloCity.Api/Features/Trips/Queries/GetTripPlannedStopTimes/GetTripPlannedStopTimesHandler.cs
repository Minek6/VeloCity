using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Trips.DTOs;
using VeloCity.Api.Features.Trips.Services;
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
        var serviceDate = await context.Trips
            .AsNoTracking()
            .Where(t => t.Id == request.TripId)
            .Select(t => (DateOnly?)t.Date)
            .FirstOrDefaultAsync(ct);

        if (!serviceDate.HasValue)
        {
            throw new NotFoundException(
                "Trip", request.TripId);
        }

        var stops = await context.TripPlannedStopTimes
            .AsNoTracking()
            .Where(t => t.TripId == request.TripId)
            .OrderBy(t => t.Sequence)
            .Select(t => new
            {
                t.Id,
                t.TripId,
                t.RouteStopId,
                t.RouteStop.StopId,
                StopName = t.RouteStop.Stop.Name,
                t.Sequence,
                t.PlannedArrivalTime,
                t.PlannedDepartureTime,

                ActualArrivalAt =
                    t.ActualStopTime == null
                        ? null
                        : t.ActualStopTime.ActualArrivalAt,

                ActualDepartureAt =
                    t.ActualStopTime == null
                        ? null
                        : t.ActualStopTime.ActualDepartureAt
            })
            .ToListAsync(ct);

        return stops.Select(t =>
            new TripPlannedStopTimeDto(
                t.Id,
                t.TripId,
                t.RouteStopId,
                t.StopId,
                t.StopName,
                t.Sequence,
                t.PlannedArrivalTime,
                t.PlannedDepartureTime,

                t.ActualArrivalAt,
                t.ActualDepartureAt,

                TripDelayCalculator.CalculateMinutes(
                    serviceDate.Value,
                    t.PlannedArrivalTime,
                    t.ActualArrivalAt),

                TripDelayCalculator.CalculateMinutes(
                    serviceDate.Value,
                    t.PlannedDepartureTime,
                    t.ActualDepartureAt)
            ))
            .ToList();
    }
}