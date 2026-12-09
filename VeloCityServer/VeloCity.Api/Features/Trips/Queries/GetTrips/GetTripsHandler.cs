using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Pagination;
using VeloCity.Api.Features.Trips.DTOs;
using VeloCity.Api.Features.Trips.Services;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Trips.Queries.GetTrips;

public class GetTripsHandler(ApplicationDbContext context)
    : IRequestHandler<GetTripsQuery, PaginatedList<TripDto>>
{
    public async Task<PaginatedList<TripDto>> Handle(
        GetTripsQuery request,
        CancellationToken ct)
    {
        var query = context.Trips
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm
                .Trim()
                .ToLowerInvariant();

            query = query.Where(t =>
                t.ScheduledTrip.Route.Line.Name
                    .ToLower().Contains(term) ||

                t.Vehicle.SideNumber
                    .ToLower().Contains(term) ||

                (t.Driver.Name + " " + t.Driver.Surname)
                    .ToLower().Contains(term) ||

                t.ScheduledTrip.Route.Name
                    .ToLower().Contains(term)
            );
        }

        if (request.Date.HasValue)
        {
            query = query.Where(t =>
                t.Date == request.Date.Value);
        }

        if (request.LineId.HasValue)
        {
            query = query.Where(t =>
                t.ScheduledTrip.Route.LineId == request.LineId.Value);
        }

        if (request.VehicleId.HasValue)
        {
            query = query.Where(t =>
                t.VehicleId == request.VehicleId.Value);
        }

        if (request.DriverId.HasValue)
        {
            query = query.Where(t =>
                t.DriverId == request.DriverId.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(t =>
                t.Status == request.Status.Value);
        }

        var dtoQuery = query
            .OrderByDescending(t => t.Date)
            .ThenBy(t => t.Id)
            .ToTripDto();

        return await PaginatedList<TripDto>.CreateAsync(
            dtoQuery,
            request.PageNumber,
            Math.Clamp(
                request.PageSize <= 0 ? 10 : request.PageSize,
                1,
                100),
            ct);
    }
}