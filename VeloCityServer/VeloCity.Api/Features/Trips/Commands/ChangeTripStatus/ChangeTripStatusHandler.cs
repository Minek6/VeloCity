using System.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Tickets.Services;
using VeloCity.Api.Features.ServiceCalendars.Services;
using VeloCity.Api.Features.Trips.Services;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Commands.ChangeTripStatus;

public class ChangeTripStatusHandler(
    ApplicationDbContext context)
    : IRequestHandler<ChangeTripStatusCommand>
{
    public async Task Handle(
        ChangeTripStatusCommand request,
        CancellationToken ct)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        try
        {
            var trip = await context.Trips
                .Include(t => t.Vehicle)
                .Include(t => t.Driver)
                .Include(t => t.PlannedStopTimes)
                    .ThenInclude(st => st.ActualStopTime)
                .Include(t => t.ScheduledTrip)
                    .ThenInclude(st => st.Route)
                        .ThenInclude(r => r.Line)
                .Include(t => t.ScheduledTrip)
                    .ThenInclude(st => st.ServiceCalendar)
                        .ThenInclude(sc => sc.Exceptions)
                .FirstOrDefaultAsync(
                    t => t.Id == request.TripId, ct)

                ?? throw new NotFoundException(
                    "Trip", request.TripId);

            if (!trip.IsActive)
            {
                throw new ConflictException(
                    "Realizacja kursu jest nieaktywna.");
            }

            var actor = await context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    u => u.Id == request.ChangedByUserId, ct);

            if (actor is null || !actor.IsActive)
            {
                throw new ConflictException(
                    "Użytkownik jest nieaktywny.");
            }

            var isAdmin = actor.Role == UserRole.Admin;

            var isAssignedDriver =
                actor.Role == UserRole.Driver &&
                actor.Id == trip.DriverId;

            if (!isAdmin && !isAssignedDriver)
            {
                throw new ForbiddenAccessException(
                    "Brak uprawnień do realizacji kursu.");
            }

            var previousStatus = trip.Status;
            var now = DateTime.UtcNow;

            switch (request.NewStatus)
            {
                case TripStatus.InProgress:

                    if (trip.Status != TripStatus.Scheduled)
                    {
                        throw new ConflictException(
                            "Kurs nie ma statusu zaplanowanego.");
                    }

                    await ValidateStartAsync(trip, ct);

                    trip.ActualStartAt = now;
                    break;

                case TripStatus.Completed:

                    if (trip.Status != TripStatus.InProgress)
                    {
                        throw new ConflictException(
                            "Kurs nie jest w trakcie realizacji.");
                    }

                    if (!isAdmin &&
                        (
                            !trip.ActualStartAt.HasValue ||
                            trip.PlannedStopTimes.Count < 2 ||
                            TripStopProgress.GetNextAction(
                                trip.PlannedStopTimes) is not null
                        ))
                    {
                        throw new ConflictException(
                            "Nie można zakończyć kursu przed " +
                            "obsłużeniem wszystkich przystanków.");
                    }

                    trip.ActualEndAt = now;
                    break;

                case TripStatus.Cancelled:

                    if (!isAdmin)
                    {
                        throw new ForbiddenAccessException(
                            "Tylko administrator może odwołać kurs.");
                    }

                    if (trip.Status != TripStatus.Scheduled &&
                        trip.Status != TripStatus.InProgress)
                    {
                        throw new ConflictException(
                            "Nie można odwołać tego kursu.");
                    }

                    if (string.IsNullOrWhiteSpace(request.Reason) ||
                        request.Reason.Trim().Length > 500)
                    {
                        throw new ConflictException(
                            "Podaj powód odwołania kursu " +
                            "(maksymalnie 500 znaków).");
                    }

                    if (trip.Status == TripStatus.InProgress)
                    {
                        trip.ActualEndAt = now;
                    }

                    var hasTickets = await context.Tickets.AnyAsync(t =>
                        t.ScheduledTripId == trip.ScheduledTripId &&
                        t.ServiceDate == trip.Date,
                        ct);

                    await TripTicketRefundService.RefundAsync(
                        context,
                        trip,
                        now,
                        ct);

                    break;

                default:

                    throw new ConflictException(
                        "Niedozwolona zmiana statusu.");
            }

            trip.Status = request.NewStatus;

            trip.StatusHistory.Add(new TripStatusHistory
            {
                TripId = trip.Id,
                PreviousStatus = previousStatus,
                NewStatus = request.NewStatus,
                ChangedByUserId = actor.Id,
                ChangedAt = now,
                Reason = request.NewStatus switch
                {
                    TripStatus.InProgress =>
                        "Rozpoczęcie realizacji kursu.",

                    TripStatus.Completed =>
                        "Zakończenie realizacji kursu.",

                    TripStatus.Cancelled =>
                        request.Reason?.Trim(),

                    _ => null
                }
            });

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

    private async Task ValidateStartAsync(
        Trip trip,
        CancellationToken ct)
    {
        if (!trip.Vehicle.IsActive ||
            !trip.Driver.IsActive ||
            trip.Driver.Role != UserRole.Driver)
        {
            throw new ConflictException(
                "Pojazd lub kierowca jest niedostępny.");
        }

        var scheduledTrip = trip.ScheduledTrip;

        if (!scheduledTrip.Route.IsActive ||
            !scheduledTrip.Route.Line.IsActive)
        {
            throw new ConflictException(
                "Linia lub wariant trasy jest nieaktywny.");
        }

        if (!ServiceCalendarHelper.IsOperating(
            scheduledTrip.ServiceCalendar, trip.Date))
        {
            throw new ConflictException(
                "Kurs nie obowiązuje w wybranym dniu.");
        }

        var times = trip.PlannedStopTimes;

        if (times.Count < 2)
        {
            throw new ConflictException(
                "Kurs posiada niekompletny rozkład.");
        }

        var plannedStart = TicketJourneyTime.GetJourneyTime(
            trip.Date,
            times.Min(t => t.PlannedDepartureTime));

        var plannedEnd = TicketJourneyTime.GetJourneyTime(
            trip.Date,
            times.Max(t => t.PlannedArrivalTime));

        var now = TicketJourneyTime.GetWarsawNow();

        if (now < plannedStart.AddMinutes(-15))
        {
            throw new ConflictException(
                "Kurs można rozpocząć najwcześniej " +
                "15 minut przed planowanym odjazdem.");
        }

        if (now >= plannedEnd)
        {
            throw new ConflictException(
                "Minęła planowana godzina zakończenia kursu.");
        }

        var conflict = await context.Trips.AnyAsync(
            t => t.Id != trip.Id &&
                 t.IsActive &&
                 t.Status == TripStatus.InProgress &&
                 (t.VehicleId == trip.VehicleId ||
                  t.DriverId == trip.DriverId),
            ct);

        if (conflict)
        {
            throw new ConflictException(
                "Kierowca lub pojazd realizuje już inny kurs.");
        }
    }
}