using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Tickets.DTOs;

public static class TicketDtoProjection
{
    public static IQueryable<TicketDto> ToTicketDto(
        this IQueryable<Ticket> tickets,
        ApplicationDbContext context)
    {
        return tickets.Select(t => new TicketDto(
            t.Id,
            t.TicketType.Name,
            t.Price,
            t.PurchasedAt,
            t.ValidFrom,
            t.ValidTo,
            t.VehicleId,
            t.IsValidated,

            // ScheduledTripId
            t.ScheduledTripId,

            // ExternalRunId
            context.ScheduledTrips
                .Where(st => st.Id == t.ScheduledTripId)
                .Select(st => st.ExternalRunId)
                .FirstOrDefault(),

            // ServiceDate
            t.ServiceDate,

            // StartStopId
            t.StartStopId,

            // StartStopName
            context.Stops
                .Where(s => s.Id == t.StartStopId)
                .Select(s => s.Name)
                .FirstOrDefault(),

            // EndStopId
            t.EndStopId,

            // EndStopName
            context.Stops
                .Where(s => s.Id == t.EndStopId)
                .Select(s => s.Name)
                .FirstOrDefault(),

            // LineNumber
            context.ScheduledTrips
                .Where(st => st.Id == t.ScheduledTripId)
                .Select(st => st.Route.Line.Name)
                .FirstOrDefault(),

            // DepartureTime
            (
                from sst in context.ScheduledStopTimes
                join rs in context.RouteStops
                    on sst.RouteStopId equals rs.Id

                where sst.ScheduledTripId == t.ScheduledTripId
                    && rs.StopId == t.StartStopId

                orderby rs.Sequence

                select (TimeSpan?)sst.DepartureTime

            ).FirstOrDefault(),

            // ArrivalTime
            (
                from sst in context.ScheduledStopTimes
                join rs in context.RouteStops
                    on sst.RouteStopId equals rs.Id

                where sst.ScheduledTripId == t.ScheduledTripId
                    && rs.StopId == t.EndStopId

                orderby sst.ArrivalTime descending

                select (TimeSpan?)sst.ArrivalTime

            ).FirstOrDefault()
        ));
    }
}