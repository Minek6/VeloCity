using System.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Common.Interfaces;
using VeloCity.Api.Features.Trips.Services;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Commands
    .RecordTripStopEvent;

public class RecordTripStopEventHandler(
    ApplicationDbContext context,
    IUserContext userContext)
    : IRequestHandler<RecordTripStopEventCommand>
{
    public async Task Handle(
        RecordTripStopEventCommand request,
        CancellationToken ct)
    {
        var driverId = userContext.Id
            ?? throw new AppException(
                "Brak autoryzacji.", 401);

        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        try
        {
            var isDriver = await context.Users
                .AnyAsync(u =>
                    u.Id == driverId &&
                    u.IsActive &&
                    u.Role == UserRole.Driver,
                    ct);

            if (!isDriver)
            {
                throw new ForbiddenAccessException(
                    "Brak uprawnień kierowcy.");
            }

            var trip = await context.Trips
                .Include(t => t.PlannedStopTimes)
                    .ThenInclude(st => st.ActualStopTime)

                .FirstOrDefaultAsync(t =>
                    t.Id == request.TripId &&
                    t.DriverId == driverId &&
                    t.IsActive,
                    ct);

            if (trip is null)
            {
                throw new NotFoundException(
                    "Trip", request.TripId);
            }

            if (trip.Status != TripStatus.InProgress ||
                !trip.ActualStartAt.HasValue)
            {
                throw new ConflictException(
                    "Kurs nie jest w trakcie realizacji.");
            }

            if (trip.PlannedStopTimes.Count < 2)
            {
                throw new ConflictException(
                    "Kurs posiada niekompletny plan.");
            }

            var nextAction = TripStopProgress
                .GetNextAction(trip.PlannedStopTimes);

            if (nextAction is null)
            {
                throw new ConflictException(
                    "Wszystkie przystanki zostały obsłużone.");
            }

            if (nextAction.Value.RouteStopId
                    != request.RouteStopId ||

                nextAction.Value.Event
                    != request.Event)
            {
                throw new ConflictException(
                    "Nieprawidłowa kolejność zdarzeń.");
            }

            var plannedStop = trip.PlannedStopTimes
                .Single(st =>
                    st.RouteStopId ==
                        request.RouteStopId);

            var now = DateTime.UtcNow;

            var lastRecordedAt = trip.PlannedStopTimes
                .SelectMany(st => new DateTime?[]
                {
                    st.ActualStopTime?.ActualArrivalAt,
                    st.ActualStopTime?.ActualDepartureAt
                })
                .Max();

            if (now < trip.ActualStartAt.Value ||
                (lastRecordedAt.HasValue &&
                 now < lastRecordedAt.Value))
            {
                throw new ConflictException(
                    "Nieprawidłowa chronologia zdarzeń.");
            }

            var actual = plannedStop.ActualStopTime;

            if (actual is null)
            {
                actual = new TripActualStopTime
                {
                    TripPlannedStopTimeId =
                        plannedStop.Id
                };

                context.TripActualStopTimes.Add(actual);
            }

            switch (request.Event)
            {
                case TripStopEvent.Arrival:

                    actual.ActualArrivalAt = now;
                    break;

                case TripStopEvent.Departure:

                    actual.ActualDepartureAt = now;
                    break;

                default:

                    throw new ConflictException(
                        "Nieprawidłowy rodzaj zdarzenia.");
            }

            await context.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg &&
                  pg.SqlState is "40001" or "23505")
        {
            throw new ConflictException(
                "Wystąpił konflikt równoczesnych operacji. " +
                "Odśwież realizację.");
        }
        catch (PostgresException ex)
            when (ex.SqlState == "40001")
        {
            throw new ConflictException(
                "Wystąpił konflikt równoczesnych operacji. " +
                "Odśwież realizację.");
        }
    }
}