using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Npgsql;
using VeloCity.Api.Models.Enums;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Common.Interfaces;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Features.Tickets.Services;
using VeloCity.Api.Features.Trips.Services;

namespace VeloCity.Api.Features.Tickets.Commands.PurchaseTicket;

public class PurchaseTicketHandler(
    ApplicationDbContext context,
    IUserContext userContext
) : IRequestHandler<PurchaseTicketCommand, int>
{
    public async Task<int> Handle(
        PurchaseTicketCommand request,
        CancellationToken ct)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, ct);

        try
        {
            var ticketId = await PurchaseAsync(request, ct);

            await transaction.CommitAsync(ct);

            return ticketId;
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

    public async Task<int> PurchaseAsync(
        PurchaseTicketCommand request,
        CancellationToken ct)
    {
        var userId = userContext.Id
            ?? throw new AppException("Unauthorized access.", 401);

        bool hasTrip = request.ScheduledTripId.HasValue;

        // Walidacja również w handlerze: nie polegamy
        // wyłącznie na uruchomieniu FluentValidation.
        bool hasAllConnectionFields =
            request.ServiceDate.HasValue &&
            request.StartStopId.HasValue &&
            request.EndStopId.HasValue;

        bool hasAnyConnectionFields =
            request.ServiceDate.HasValue ||
            request.StartStopId.HasValue ||
            request.EndStopId.HasValue;

        if ((hasTrip && !hasAllConnectionFields) ||
            (!hasTrip && hasAnyConnectionFields))
        {
            throw new AppException(
                "Incomplete connection information.");
        }

        if (request.TicketTypeId <= 0)
            throw new AppException("Invalid ticket type.");

        if (hasTrip)
        {
            if (request.ScheduledTripId!.Value <= 0 ||
                request.StartStopId!.Value <= 0 ||
                request.EndStopId!.Value <= 0 ||
                request.StartStopId == request.EndStopId)
            {
                throw new AppException(
                    "Invalid connection parameters.");
            }

            var serviceDate = request.ServiceDate!.Value;

            var trip = await context.Trips
                .AsNoTracking()

                .AvailableOn(serviceDate)

                .Include(t => t.PlannedStopTimes)
                    .ThenInclude(st => st.RouteStop)
                        .ThenInclude(rs => rs.Stop)

                .FirstOrDefaultAsync(t =>
                    t.ScheduledTripId ==
                        request.ScheduledTripId.Value,
                    ct);

            if (trip is null)
            {
                throw new ConflictException(
                    "Nie można kupić biletu. " +
                    "Realizacja kursu nie jest dostępna.");
            }

            var timedStops = trip.PlannedStopTimes
                .Where(st => st.RouteStop.Stop.IsActive)
                .ToList();

            var validPairs = (
                from start in timedStops
                from end in timedStops

                where
                    start.RouteStop.StopId ==
                        request.StartStopId.Value &&

                    end.RouteStop.StopId ==
                        request.EndStopId.Value &&

                    start.Sequence < end.Sequence &&

                    start.PlannedDepartureTime <=
                        end.PlannedArrivalTime

                select new
                {
                    StartId = start.Id,
                    start.PlannedDepartureTime,
                    end.PlannedArrivalTime
                }

            ).ToList();

            if (validPairs.Count == 0)
            {
                throw new ConflictException(
                    "Nie znaleziono poprawnego połączenia.");
            }

            if (validPairs.Count > 1)
            {
                throw new AppException(
                    "Nie można jednoznacznie określić " +
                    "wybranego połączenia.");
            }

            var now = TicketJourneyTime.GetWarsawNow();

            var startId = validPairs[0].StartId;

            var canBoard = await context.TripPlannedStopTimes
                .AsNoTracking()
                .Where(PassengerBoarding.CanBoardOn(
                    trip.Date,
                    now))
                .AnyAsync(st =>
                    st.Id == startId &&
                    st.TripId == trip.Id,
                    ct);

            if (!canBoard)
            {
                throw new ConflictException(
                    "Nie można kupić biletu. " +
                    "Autobus odjechał z wybranego przystanku " +
                    "lub wejście do pojazdu nie jest już dostępne.");
            }
        }

        var ticketType = await context.TicketTypes
            .FindAsync([request.TicketTypeId], ct)
            ?? throw new NotFoundException(
                "TicketType", request.TicketTypeId);

        if (!ticketType.IsActive)
            throw new AppException(
                "This ticket type is no longer available.");

        // Podstawowa walidacja strefy.
        // Pełne zasady taryfy dodamy osobno.
        var user = await context.Users.FindAsync([userId], ct)
            ?? throw new AppException("User not found.", 404);

        if (user.Balance < ticketType.Price)
            throw new AppException(
                "Insufficient funds. Please top up your wallet.");

        user.Balance -= ticketType.Price;

        var ticket = new Ticket
        {
            UserId = userId,
            TicketTypeId = ticketType.Id,
            Price = ticketType.Price,
            PurchasedAt = DateTime.UtcNow,
            IsValidated = false,

            ScheduledTripId = request.ScheduledTripId,
            ServiceDate = request.ServiceDate,
            StartStopId = request.StartStopId,
            EndStopId = request.EndStopId
        };

        context.Tickets.Add(ticket);
        await context.SaveChangesAsync(ct);

        return ticket.Id;
    }
}
