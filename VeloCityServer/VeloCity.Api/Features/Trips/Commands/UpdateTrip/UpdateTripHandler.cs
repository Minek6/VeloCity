using System.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Trips.Services;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Commands.UpdateTrip;

public class UpdateTripHandler(ApplicationDbContext context)
    : IRequestHandler<UpdateTripCommand>
{
    public async Task Handle(
        UpdateTripCommand request,
        CancellationToken ct)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        try
        {
            var trip = await context.Trips
                .FirstOrDefaultAsync(
                    t => t.Id == request.Id,
                    ct)

                ?? throw new NotFoundException(
                    "Trip", request.Id);

            if (!trip.IsActive ||
                trip.Status != TripStatus.Scheduled)
            {
                throw new ConflictException(
                    "Można edytować wyłącznie " +
                    "zaplanowane realizacje kursów.");
            }

            if (!trip.ScheduledTripId.HasValue)
            {
                throw new ConflictException(
                    "Realizacja nie jest powiązana " +
                    "z planowanym kursem.");
            }

            await TripAssignmentValidator.ValidateAsync(
                context,
                trip.ScheduledTripId.Value,
                request.VehicleId,
                request.DriverId,
                trip.Date,
                excludedTripId: trip.Id,
                ct);

            trip.VehicleId = request.VehicleId;
            trip.DriverId = request.DriverId;

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg &&
                  pg.SqlState == "40001")
        {
            throw new ConflictException(
                "Wystąpił konflikt równoczesnych operacji.");
        }
        catch (PostgresException ex)
            when (ex.SqlState == "40001")
        {
            throw new ConflictException(
                "Wystąpił konflikt równoczesnych operacji.");
        }
    }
}