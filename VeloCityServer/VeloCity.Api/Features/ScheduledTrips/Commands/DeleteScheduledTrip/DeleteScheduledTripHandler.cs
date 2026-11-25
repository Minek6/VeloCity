using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.ScheduledTrips
    .Commands.DeleteScheduledTrip;

public class DeleteScheduledTripHandler(
    ApplicationDbContext context)
    : IRequestHandler<DeleteScheduledTripCommand>
{
    public async Task Handle(
        DeleteScheduledTripCommand request,
        CancellationToken ct)
    {
        var trip = await context.ScheduledTrips
            .Include(st => st.StopTimes)
            .FirstOrDefaultAsync(
                st => st.Id == request.Id,
                ct);

        if (trip is null)
        {
            throw new NotFoundException(
                "ScheduledTrip", request.Id);
        }

        var hasTrips = await context.ScheduledTrips
            .AnyAsync(st =>
                st.Id == request.Id &&
                st.Trips.Any(),
                ct);

        if (hasTrips)
        {
            throw new ConflictException(
                "Nie można usunąć kursu posiadającego " +
                "powiązane realizacje.");
        }

        var hasTickets = await context.Tickets
            .AnyAsync(t =>
                t.ScheduledTripId == request.Id,
                ct);

        if (hasTickets)
        {
            throw new ConflictException(
                "Nie można usunąć kursu, " +
                "do którego przypisano bilety.");
        }

        context.ScheduledStopTimes.RemoveRange(
            trip.StopTimes);

        context.ScheduledTrips.Remove(trip);

        await context.SaveChangesAsync(ct);
    }
}