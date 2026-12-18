using VeloCity.Api.Models.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Common.Interfaces;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Features.Tickets.DTOs;
using VeloCity.Api.Features.Tickets.Services;
using System.Data;
using Npgsql;

namespace VeloCity.Api.Features.Tickets.Commands.ValidateTicket;

public class ValidateTicketHandler(
    ApplicationDbContext context,
    IUserContext userContext,
    IConfiguration configuration
) : IRequestHandler<ValidateTicketCommand>
{
    public async Task Handle(
        ValidateTicketCommand request,
        CancellationToken ct)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        try
        {
            await ValidateAsync(request, ct);

            await transaction.CommitAsync(ct);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException pg &&
                pg.SqlState == "40001")
        {
            throw new ConflictException(
                "Wystąpił konflikt równoczesnych operacji. " +
                "Spróbuj ponownie.");
        }
        catch (PostgresException ex)
            when (ex.SqlState == "40001")
        {
            throw new ConflictException(
                "Wystąpił konflikt równoczesnych operacji. " +
                "Spróbuj ponownie.");
        }
    }

    public async Task ValidateAsync(
        ValidateTicketCommand request,
        CancellationToken ct)
    {
        var userId = userContext.Id
            ?? throw new AppException(
                "Unauthorized access.", 401);

        if (request.TicketId <= 0 || request.VehicleId is <= 0)
            throw new AppException(
                "Invalid ticket or vehicle ID.", 400);

        var ticket = await context.Tickets
            .AsNoTracking()
            .Include(t => t.TicketType)
            .FirstOrDefaultAsync(
                t => t.Id == request.TicketId, ct)
            ?? throw new NotFoundException(
                "Ticket", request.TicketId);

        if (ticket.UserId != userId)
            throw new AppException(
                "You do not own this ticket.", 403);

        if (ticket.IsValidated)
            throw new AppException(
                "This ticket has already been validated.", 400);

        int vehicleId;

        if (ticket.ScheduledTripId.HasValue)
        {
            // Bilet na konkretne połączenie.

            var ticketDetails = await context.Tickets
                .AsNoTracking()
                .Where(t => t.Id == ticket.Id)
                .ToTicketDto(context)
                .FirstAsync(ct);

            if (ticketDetails.IsTripCancelled)
            {
                throw new ConflictException(
                    "Nie można skasować biletu. " +
                    "Kurs został anulowany.");
            }

            if (ticketDetails.IsRefunded)
            {
                throw new ConflictException(
                    "Środki za bilet zostały zwrócone.");
            }

            if (ticketDetails.IsExpired)
            {
                throw new AppException(
                    "Bilet utracił ważność.", 400);
            }

            var today = DateOnly.FromDateTime(
                TicketJourneyTime.GetWarsawNow());

            if (!ticket.ServiceDate.HasValue ||
                ticket.ServiceDate.Value > today)
            {
                throw new AppException(
                    "Nie można jeszcze skasować tego biletu.", 400);
            }

            var trip = await context.Trips
                .AsNoTracking()
                .SingleOrDefaultAsync(t =>
                    t.ScheduledTripId == ticket.ScheduledTripId.Value &&
                    t.Date == ticket.ServiceDate.Value,
                    ct);

            if (trip is null)
            {
                throw new ConflictException(
                    "Nie znaleziono realizacji kursu.");
            }

            if (!trip.IsActive ||
                trip.Status != TripStatus.InProgress ||
                !trip.ActualStartAt.HasValue)
            {
                throw new ConflictException(
                    "Bilet można aktywować po rozpoczęciu kursu.");
            }

            vehicleId = trip.VehicleId;

            if (request.VehicleId.HasValue &&
                request.VehicleId.Value != vehicleId)
            {
                throw new ConflictException(
                    "Wybrany pojazd nie realizuje tego kursu.");
            }
        }
        else
        {
            // Bilet bez przypisanego połączenia.

            if (!request.VehicleId.HasValue)
            {
                throw new AppException(
                    "Wybierz pojazd, w którym chcesz aktywować bilet.",
                    400);
            }

            vehicleId = request.VehicleId.Value;
        }

        var vehicleExists = await context.Vehicles
            .AnyAsync(v =>
                v.Id == vehicleId &&
                v.IsActive,
                ct);

        if (!vehicleExists)
        {
            throw new AppException(
                "Pojazd nie istnieje lub jest nieaktywny.", 400);
        }

        var now = DateTime.UtcNow;

        var isDemo =
            configuration["Timetable:Mode"] == "Demo";

        var duration = ticket.TicketType.DurationInMinutes;

        if (duration <= 0)
        {
            if (!isDemo)
            {
                throw new AppException(
                    "Single tickets require a configured validity policy.",
                    400);
            }

            duration = configuration.GetValue<int>(
                "Timetable:DemoSingleTicketValidityMinutes");

            if (duration <= 0)
            {
                throw new AppException(
                    "Invalid demo ticket validity configuration.",
                    500);
            }
        }

        DateTime? validTo = now.AddMinutes(duration);

        // Atomowa aktywacja.
        // Tylko pierwsze żądanie może zmienić status biletu.
        var updated = await context.Tickets
            .Where(t =>
                t.Id == request.TicketId &&
                t.UserId == userId &&
                !t.IsValidated)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(t => t.IsValidated, true)
                .SetProperty(
                    t => t.VehicleId,
                    (int?)vehicleId)
                .SetProperty(t => t.ValidFrom, (DateTime?)now)
                .SetProperty(t => t.ValidTo, validTo),
                ct);

        if (updated != 1)
            throw new AppException(
                "Ticket was already activated.", 409);
    }
}
