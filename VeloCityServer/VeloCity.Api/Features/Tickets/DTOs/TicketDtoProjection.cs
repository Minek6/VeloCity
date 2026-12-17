using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Models.Enums;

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
                from pst in context.TripPlannedStopTimes

                where
                    pst.Trip.ScheduledTripId ==
                        t.ScheduledTripId &&

                    pst.Trip.Date == t.ServiceDate &&

                    pst.RouteStop.StopId == t.StartStopId

                orderby pst.Sequence

                select (TimeSpan?)pst.PlannedDepartureTime

            ).FirstOrDefault()

            ??

            (
                from sst in context.ScheduledStopTimes

                join rs in context.RouteStops
                    on sst.RouteStopId equals rs.Id

                where
                    sst.ScheduledTripId == t.ScheduledTripId &&

                    rs.StopId == t.StartStopId

                orderby rs.Sequence

                select (TimeSpan?)sst.DepartureTime

            ).FirstOrDefault(),

            // ArrivalTime
            (
                from pst in context.TripPlannedStopTimes

                where
                    pst.Trip.ScheduledTripId ==
                        t.ScheduledTripId &&

                    pst.Trip.Date == t.ServiceDate &&

                    pst.RouteStop.StopId == t.EndStopId

                orderby pst.Sequence descending

                select (TimeSpan?)pst.PlannedArrivalTime

            ).FirstOrDefault()

            ??

            (
                from sst in context.ScheduledStopTimes

                join rs in context.RouteStops
                    on sst.RouteStopId equals rs.Id

                where
                    sst.ScheduledTripId == t.ScheduledTripId &&

                    rs.StopId == t.EndStopId

                orderby rs.Sequence descending

                select (TimeSpan?)sst.ArrivalTime

            ).FirstOrDefault(),

            // IsTripCancelled
            t.ScheduledTripId.HasValue &&
            t.ServiceDate.HasValue &&
            context.Trips.Any(trip =>
                trip.ScheduledTripId == t.ScheduledTripId &&
                trip.Date == t.ServiceDate &&
                trip.Status == TripStatus.Cancelled),

            // RefundAmount
            context.TicketRefunds
                .Where(r => r.TicketId == t.Id)
                .Select(r => (decimal?)r.Amount)
                .FirstOrDefault(),

            // RefundedAt
            context.TicketRefunds
                .Where(r => r.TicketId == t.Id)
                .Select(r => (DateTime?)r.RefundedAt)
                .FirstOrDefault(),

            // RealizationStatus
            context.Trips
                .Where(trip =>
                    trip.ScheduledTripId == t.ScheduledTripId &&
                    trip.Date == t.ServiceDate)
                .Select(trip => (TripStatus?)trip.Status)
                .FirstOrDefault(),

            // ActualDestinationArrivalAt
            (
                from pst in context.TripPlannedStopTimes

                where
                    pst.Trip.ScheduledTripId ==
                        t.ScheduledTripId &&

                    pst.Trip.Date == t.ServiceDate &&

                    pst.RouteStop.StopId == t.EndStopId

                orderby pst.Sequence descending

                select pst.ActualStopTime == null
                    ? (DateTime?)null
                    : pst.ActualStopTime.ActualArrivalAt

                ).FirstOrDefault(),

                // CancellationReason
                context.Trips
                    .Where(trip =>
                        t.ScheduledTripId.HasValue &&
                        t.ServiceDate.HasValue &&
                        trip.ScheduledTripId == t.ScheduledTripId &&
                        trip.Date == t.ServiceDate &&
                        trip.Status == TripStatus.Cancelled)
                    .SelectMany(trip => trip.StatusHistory)
                    .Where(history =>
                        history.NewStatus == TripStatus.Cancelled)
                    .OrderByDescending(history => history.ChangedAt)
                    .ThenByDescending(history => history.Id)
                    .Select(history => history.Reason)
                    .FirstOrDefault()

                ));
    }
}