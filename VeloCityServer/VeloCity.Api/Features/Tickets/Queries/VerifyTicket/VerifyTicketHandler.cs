using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Features.Tickets.DTOs;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Tickets.Queries.VerifyTicket;

public class VerifyTicketHandler(
    ApplicationDbContext context)
    : IRequestHandler<VerifyTicketQuery, TicketVerificationResultDto>
{
    public async Task<TicketVerificationResultDto> Handle(VerifyTicketQuery request,
        CancellationToken ct)
    {
        var ticket = await context.Tickets
            .AsNoTracking()
            .Where(t => t.Id == request.TicketId)
            .ToTicketDto(context)
            .FirstOrDefaultAsync(ct);


        if (ticket == null)
            return new TicketVerificationResultDto(false,
                "Ticket not found or fake.",
                null,
                null);

        if (ticket.IsExpired)
        {
            return new TicketVerificationResultDto(
                false,
                "Ticket has expired.",
                ticket.TicketTypeName,
                ticket.ValidTo);
        }

        if (!ticket.IsValidated)
            return new TicketVerificationResultDto(false,
                "Ticket is not validated.",
                ticket.TicketTypeName,
                null);


        if (ticket.VehicleId != request.VehicleId)
            return new TicketVerificationResultDto(
                false,
                $"Ticket validated in a different vehicle (ID: {ticket.VehicleId}).",
                ticket.TicketTypeName,
                ticket.ValidTo);

        var now = DateTime.UtcNow;

        if (!ticket.ValidFrom.HasValue ||
            ticket.ValidFrom.Value > now ||
            !ticket.ValidTo.HasValue ||
            ticket.ValidTo.Value <= now)
        {
            return new TicketVerificationResultDto(
                false,
                "Ticket is not currently valid.",
                ticket.TicketTypeName,
                ticket.ValidTo);
        }

        return new TicketVerificationResultDto(true,
            "Ticket is VALID.",
            ticket.TicketTypeName,
            ticket.ValidTo);
    }
}
