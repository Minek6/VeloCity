using System.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Trips.Services;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Commands.CreateTrip;

public class CreateTripHandler(ApplicationDbContext context)
    : IRequestHandler<CreateTripCommand, int>
{
    public async Task<int> Handle(
        CreateTripCommand request,
        CancellationToken ct)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        try
        {
            var exists = await context.Trips.AnyAsync(
                t => t.ScheduledTripId == request.ScheduledTripId &&
                     t.Date == request.Date,
                ct);

            if (exists)
            {
                throw new ConflictException(
                    "Realizacja tego kursu już istnieje.");
            }

            var scheduledTrip =
                await TripAssignmentValidator.ValidateAsync(
                    context,
                    request.ScheduledTripId,
                    request.VehicleId,
                    request.DriverId,
                    request.Date,
                    excludedTripId: null,
                    ct);

            var trip = new Trip
            {
                ScheduledTripId = scheduledTrip.Id,
                VehicleId = request.VehicleId,
                DriverId = request.DriverId,
                Date = request.Date,
                Status = TripStatus.Scheduled,
                IsActive = true
            };

            var stopTimes = scheduledTrip.StopTimes
                .ToDictionary(st => st.RouteStopId);

            foreach (var routeStop in scheduledTrip.Route.RouteStops
                .OrderBy(rs => rs.Sequence))
            {
                var stopTime = stopTimes[routeStop.Id];

                trip.PlannedStopTimes.Add(new TripPlannedStopTime
                {
                    RouteStopId = routeStop.Id,
                    Sequence = routeStop.Sequence,
                    PlannedArrivalTime = stopTime.ArrivalTime,
                    PlannedDepartureTime = stopTime.DepartureTime
                });
            }

            trip.StatusHistory.Add(new TripStatusHistory
            {
                PreviousStatus = null,
                NewStatus = TripStatus.Scheduled,
                ChangedByUserId = request.ChangedByUserId,
                ChangedAt = DateTime.UtcNow,
                Reason = "Utworzenie realizacji kursu."
            });

            context.Trips.Add(trip);

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return trip.Id;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg &&
                  pg.SqlState is "23505" or "40001")
        {
            throw new ConflictException(
                "Konflikt przydziału kursu. " +
                "Odśwież dane i spróbuj ponownie.");
        }
        catch (PostgresException ex)
            when (ex.SqlState == "40001")
        {
            throw new ConflictException(
                "Wystąpił konflikt równoczesnych operacji.");
        }
    }
}