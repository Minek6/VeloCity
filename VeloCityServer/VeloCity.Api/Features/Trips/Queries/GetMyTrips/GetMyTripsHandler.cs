using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Common.Interfaces;
using VeloCity.Api.Features.Tickets.Services;
using VeloCity.Api.Features.Trips.DTOs;
using VeloCity.Api.Features.Trips.Services;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Queries.GetMyTrips;

public class GetMyTripsHandler(
    ApplicationDbContext context,
    IUserContext userContext)
    : IRequestHandler<GetMyTripsQuery, List<TripDto>>
{
    public async Task<List<TripDto>> Handle(
        GetMyTripsQuery request,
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

        var today = DateOnly.FromDateTime(
            TicketJourneyTime.GetWarsawNow());

        var tomorrow = today.AddDays(1);

        return await context.Trips
            .AsNoTracking()
            .Where(t =>
                t.DriverId == driverId &&
                t.IsActive &&
                (
                    t.Date == today ||
                    t.Date == tomorrow ||
                    t.Status == TripStatus.InProgress
                ))
            .OrderByDescending(t =>
                t.Status == TripStatus.InProgress)
            .ThenBy(t => t.Date)
            .ThenBy(t => t.PlannedStopTimes
                .Select(st =>
                    (TimeSpan?)st.PlannedDepartureTime)
                .Min())
            .ThenBy(t => t.Id)
            .ToTripDto()
            .ToListAsync(ct);
    }
}