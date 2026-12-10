using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Tickets.Services;

public static class TripTicketRefundService
{
    public static async Task RefundAsync(
        ApplicationDbContext context,
        Trip trip,
        DateTime refundedAt,
        CancellationToken ct)
    {
        if (context.Database.CurrentTransaction is null)
        {
            throw new InvalidOperationException(
                "Zwrot wymaga aktywnej transakcji.");
        }

        var refundAll =
            trip.Status == TripStatus.Scheduled &&
            !trip.ActualStartAt.HasValue;

        var tickets = await context.Tickets
            .AsNoTracking()
            .Where(t =>
                t.ScheduledTripId == trip.ScheduledTripId &&
                t.ServiceDate == trip.Date &&

                (refundAll || !t.IsValidated) &&

                !context.TicketRefunds.Any(r =>
                    r.TicketId == t.Id))

            .OrderBy(t => t.UserId)
            .ThenBy(t => t.Id)
            .ToListAsync(ct);

        foreach (var ticket in tickets)
        {
            var amount = ticket.Price;

            if (amount < 0)
            {
                throw new ConflictException(
                    $"Bilet #{ticket.Id} posiada " +
                    "nieprawidłową cenę.");
            }

            var updated = await context.Users
                .Where(u => u.Id == ticket.UserId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        u => u.Balance,
                        u => u.Balance + amount),
                    ct);

            if (updated != 1)
            {
                throw new ConflictException(
                    $"Nie udało się rozliczyć " +
                    $"biletu #{ticket.Id}.");
            }

            var balanceAfter = await context.Users
                .AsNoTracking()
                .Where(u => u.Id == ticket.UserId)
                .Select(u => u.Balance)
                .SingleAsync(ct);

            var refund = new TicketRefund
            {
                TicketId = ticket.Id,
                TripId = trip.Id,

                Amount = amount,

                BalanceBefore =
                    balanceAfter - amount,

                BalanceAfter = balanceAfter,

                RefundedAt = refundedAt
            };

            context.TicketRefunds.Add(refund);
        }
    }
}