using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Common.Interfaces;
using VeloCity.Api.Features.Routes.Services;
using VeloCity.Api.Features.Tickets.Services;
using VeloCity.Api.Features.Trips.Services;
using VeloCity.Api.Features.Trips.DTOs;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Queries
    .GetMyTripDetails;

public class GetMyTripDetailsHandler(
    ApplicationDbContext context,
    IUserContext userContext)
    : IRequestHandler<
        GetMyTripDetailsQuery,
        DriverTripDetailsDto>
{
    public async Task<DriverTripDetailsDto> Handle(
        GetMyTripDetailsQuery request,
        CancellationToken ct)
    {
        var driverId = userContext.Id
            ?? throw new AppException(
                "Brak autoryzacji.", 401);

        var isDriver = await context.Users
            .AnyAsync(u =>
                u.Id == driverId &&
                u.Role == UserRole.Driver &&
                u.IsActive,
                ct);

        if (!isDriver)
        {
            throw new ForbiddenAccessException(
                "Brak uprawnień kierowcy.");
        }

        var trip = await context.Trips
            .AsNoTracking()

            .Include(t => t.Driver)
            .Include(t => t.Vehicle)

            .Include(t => t.ScheduledTrip)
                .ThenInclude(st => st.Route)
                    .ThenInclude(r => r.Line)

            .Include(t => t.ScheduledTrip)
                .ThenInclude(st => st.Route)
                    .ThenInclude(r => r.RouteStops)
                        .ThenInclude(rs => rs.Stop)

            .Include(t => t.PlannedStopTimes)
                .ThenInclude(st => st.RouteStop)
                    .ThenInclude(rs => rs.Stop)

            .Include(t => t.PlannedStopTimes)
                .ThenInclude(st => st.ActualStopTime)

            .AsSingleQuery()

            .FirstOrDefaultAsync(t =>
                t.Id == request.TripId &&
                t.DriverId == driverId &&
                t.IsActive,
                ct);

        if (trip is null)
        {
            throw new NotFoundException(
                "Trip", request.TripId);
        }

        var route = trip.ScheduledTrip.Route;

        var plannedStops = trip.PlannedStopTimes
            .OrderBy(st => st.Sequence)
            .ToList();

        var tripDto = new TripDto(
            trip.Id,
            trip.ScheduledTripId,

            route.LineId,
            route.Line.Name,

            route.Id,
            route.Name,

            trip.VehicleId,
            trip.Vehicle.SideNumber,

            trip.DriverId,
            trip.Driver.Name + " " +
                trip.Driver.Surname,

            trip.Date,
            trip.Status.ToString(),
            trip.IsActive,

            plannedStops
                .Select(st =>
                    (TimeSpan?)st.PlannedDepartureTime)
                .Min(),

            plannedStops
                .Select(st =>
                    (TimeSpan?)st.PlannedArrivalTime)
                .Max(),

            trip.ActualStartAt,
            trip.ActualEndAt
        );

        var stops = plannedStops
            .Select(st => new DriverTripStopDto(
                st.RouteStopId,
                st.RouteStop.StopId,
                st.RouteStop.Stop.Name,
                st.Sequence,

                st.RouteStop.Stop.Latitude,
                st.RouteStop.Stop.Longitude,

                st.RouteStop.Stop.IsActive,

                TicketJourneyTime.GetJourneyTime(
                    trip.Date,
                    st.PlannedArrivalTime),

                TicketJourneyTime.GetJourneyTime(
                    trip.Date,
                    st.PlannedDepartureTime),

                st.ActualStopTime?.ActualArrivalAt,

                st.ActualStopTime?.ActualDepartureAt,

                TripDelayCalculator.CalculateMinutes(
                    trip.Date,
                    st.PlannedArrivalTime,
                    st.ActualStopTime?.ActualArrivalAt),

                TripDelayCalculator.CalculateMinutes(
                    trip.Date,
                    st.PlannedDepartureTime,
                    st.ActualStopTime?.ActualDepartureAt)
            ))
            .ToList();

        var geometry = RouteGeometryHelper
            .GetSavedGeometry(route);

        var routeStopIds = route.RouteStops
            .OrderBy(rs => rs.Sequence)
            .Select(rs => rs.Id);

        var plannedStopIds = plannedStops
            .Select(st => st.RouteStopId);

        if (!routeStopIds.SequenceEqual(plannedStopIds))
        {
            geometry = null;
        }

        var nextAction = TripStopProgress
            .GetNextAction(plannedStops);

        var isInProgress =
            trip.Status == TripStatus.InProgress &&
            trip.ActualStartAt.HasValue;

        DriverTripNextActionDto? nextActionDto = null;

        if (isInProgress &&
            plannedStops.Count >= 2 &&
            nextAction.HasValue)
        {
            nextActionDto = new DriverTripNextActionDto(
                nextAction.Value.RouteStopId,
                nextAction.Value.Event.ToString()
            );
        }

        var canComplete =
            isInProgress &&
            plannedStops.Count >= 2 &&
            nextAction is null;

        return new DriverTripDetailsDto(
            tripDto,
            stops,
            geometry,
            nextActionDto,
            canComplete
        );
    }
}