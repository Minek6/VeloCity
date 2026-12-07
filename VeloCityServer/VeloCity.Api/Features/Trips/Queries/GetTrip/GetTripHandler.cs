using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Features.Trips.DTOs;
using VeloCity.Api.Features.Trips.Services;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Trips.Queries.GetTrip;

public class GetTripHandler(ApplicationDbContext context)
    : IRequestHandler<GetTripQuery, TripDto>
{
    public async Task<TripDto> Handle(
        GetTripQuery request,
        CancellationToken ct)
    {
        return await context.Trips
            .AsNoTracking()
            .Where(t => t.Id == request.Id)
            .ToTripDto()
            .FirstOrDefaultAsync(ct)

            ?? throw new NotFoundException(
                "Trip", request.Id);
    }
}