using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Routes.Commands.UpdateRouteStopSequence;

public class UpdateRouteStopSequenceHandler(
    ApplicationDbContext context)
    : IRequestHandler<UpdateRouteStopSequenceCommand>
{
    public async Task Handle(
        UpdateRouteStopSequenceCommand request,
        CancellationToken ct)
    {
        if (request.RouteId <= 0 ||
            request.RouteStopIds is null ||
            request.RouteStopIds.Count == 0 ||
            request.RouteStopIds.Any(id => id <= 0) ||
            request.RouteStopIds.Distinct().Count() !=
            request.RouteStopIds.Count)
        {
            throw new ConflictException(
                "Nieprawidłowa lista pozycji przystanków.");
        }

        await using var transaction =
            await context.Database.BeginTransactionAsync(ct);
        
        var route = await context.Routes
            .AsNoTracking()
            .FirstOrDefaultAsync(
                r => r.Id == request.RouteId, ct);

        if (route is null)
        {
            throw new NotFoundException(
                "Route", request.RouteId);
        }

        if (route.IsActive)
        {
            throw new ConflictException(
                "Najpierw dezaktywuj wariant, " +
                "aby zmienić kolejność przystanków.");
        }

        var stops = await context.RouteStops
            .Where(rs => rs.RouteId == request.RouteId)
            .ToListAsync(ct);

        var existingIds = stops
            .Select(s => s.Id)
            .ToHashSet();

        if (stops.Count != request.RouteStopIds.Count ||
            request.RouteStopIds.Any(id => !existingIds.Contains(id)))
        {
            throw new ConflictException(
                "Lista nie zawiera dokładnie wszystkich " +
                "pozycji przystanków wybranego wariantu.");
        }

        // Nie zmieniamy kolejności wariantu
        // wykorzystywanego już w rozkładach jazdy.
        var stopIds = stops.Select(s => s.Id).ToList();

        var hasScheduledTrips = await context.ScheduledTrips
            .AnyAsync(st => st.RouteId == request.RouteId, ct);

        var hasScheduledTimes =
            await context.ScheduledStopTimes
                .AnyAsync(sst =>
                    stopIds.Contains(sst.RouteStopId),
                    ct);

        if (hasScheduledTrips || hasScheduledTimes)
        {
            throw new ConflictException(
                "Nie można zmienić kolejności przystanków, " +
                "ponieważ wariant jest używany w rozkładzie jazdy.");
        }

        // Etap 1: przeniesienie pozycji na tymczasowe,
        // niezajęte numery Sequence.
        // Dzięki temu nie naruszamy unikalnego indeksu
        // (RouteId, Sequence) w PostgreSQL.
        var temporaryStart = checked(
            stops.Max(s => s.Sequence) + 1);

        for (int i = 0; i < stops.Count; i++)
        {
            stops[i].Sequence =
                checked(temporaryStart + i);
        }

        await context.SaveChangesAsync(ct);

        // Etap 2: ustawienie właściwej kolejności. 1-N
        var stopsById = stops.ToDictionary(s => s.Id);

        for (int i = 0; i < request.RouteStopIds.Count; i++)
        {
            var routeStopId = request.RouteStopIds[i];

            stopsById[routeStopId].Sequence = i + 1;
        }

        await context.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);
    }
}
