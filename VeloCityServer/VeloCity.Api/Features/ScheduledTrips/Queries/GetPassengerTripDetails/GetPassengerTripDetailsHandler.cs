using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.ScheduledTrips.DTOs;
using VeloCity.Api.Features.ServiceCalendars.Services;
using VeloCity.Api.Features.Tickets.Services;
using VeloCity.Api.Features.Routes.Services;
using VeloCity.Api.Models.Data;


namespace VeloCity.Api.Features.ScheduledTrips
    .Queries.GetPassengerTripDetails;

public class GetPassengerTripDetailsHandler(
    ApplicationDbContext context)
    : IRequestHandler<
        GetPassengerTripDetailsQuery,
        PassengerTripDetailsDto>
{
    public async Task<PassengerTripDetailsDto> Handle(
        GetPassengerTripDetailsQuery request,
        CancellationToken ct)
    {
        var trip = await context.ScheduledTrips
            .AsNoTracking()

            .Include(st => st.Route)
                .ThenInclude(r => r.Line)

            .Include(st => st.Route)
                .ThenInclude(r => r.RouteStops)
                    .ThenInclude(rs => rs.Stop)

            .Include(st => st.ServiceCalendar)
                .ThenInclude(c => c.Exceptions)

            .Include(st => st.StopTimes)
                .ThenInclude(sst => sst.RouteStop)
                    .ThenInclude(rs => rs.Stop)

            .AsSplitQuery()

            .FirstOrDefaultAsync(st =>
                st.Id == request.ScheduledTripId &&
                st.Route.IsActive &&
                st.Route.Line.IsActive,
                ct);

        if (trip is null)
        {
            throw new NotFoundException(
                "ScheduledTrip",
                request.ScheduledTripId);
        }

        if (!ServiceCalendarHelper.IsOperating(
                trip.ServiceCalendar,
                request.ServiceDate))
        {
            throw new ConflictException(
                "Kurs nie odbywa się w wybranym dniu.");
        }

        var now = TicketJourneyTime.GetWarsawNow();

        var stopTimes = trip.StopTimes
            .Where(st =>
                st.RouteStop.RouteId == trip.RouteId)
            .OrderBy(st => st.RouteStop.Sequence)
            .ToList();

        if (stopTimes.Count < 2)
        {
            throw new ConflictException(
                "Kurs nie posiada wystarczających " +
                "danych rozkładu jazdy.");
        }

        var timedRouteStopIds = stopTimes
            .Select(st => st.RouteStopId)
            .ToHashSet();

        var isComplete = trip.Route.RouteStops
            .All(rs => timedRouteStopIds.Contains(rs.Id));

        var stops = stopTimes.Select((st, index) =>
        {
            var arrivalAt =
                TicketJourneyTime.GetJourneyTime(
                    request.ServiceDate,
                    st.ArrivalTime);

            var departureAt =
                TicketJourneyTime.GetJourneyTime(
                    request.ServiceDate,
                    st.DepartureTime);

            return new PassengerTripStopDto(
                st.RouteStopId,
                st.RouteStop.StopId,
                st.RouteStop.Stop.Name,
                st.RouteStop.Sequence,
                st.RouteStop.Stop.Latitude,
                st.RouteStop.Stop.Longitude,
                st.RouteStop.Stop.IsActive,
                arrivalAt,
                departureAt,

                st.RouteStop.Stop.IsActive &&
                departureAt > now &&
                index < stopTimes.Count - 1
            );
        }).ToList();

        var geometry = RouteGeometryHelper
            .GetSavedGeometry(trip.Route);

        return new PassengerTripDetailsDto(
            trip.Id,
            trip.RouteId,
            trip.Route.LineId,
            trip.Route.Line.Name,
            trip.Route.Name,
            request.ServiceDate,
            isComplete,
            stops,
            geometry
        );
    }
}