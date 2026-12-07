using MediatR;
using VeloCity.Api.Common.Pagination;
using VeloCity.Api.Features.Trips.DTOs;
using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Features.Trips.Queries.GetTrips;

public record GetTripsQuery(
    string? SearchTerm,
    int PageNumber,
    int PageSize,
    DateOnly? Date = null,
    int? LineId = null,
    int? VehicleId = null,
    int? DriverId = null,
    TripStatus? Status = null
) : IRequest<PaginatedList<TripDto>>;