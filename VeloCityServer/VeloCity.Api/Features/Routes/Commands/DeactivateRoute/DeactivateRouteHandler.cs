using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models.Data;

namespace VeloCity.Api.Features.Routes.Commands.DeactivateRoute;

public class DeactivateRouteHandler(ApplicationDbContext context)
    : IRequestHandler<DeactivateRouteCommand>
{
    public async Task Handle(
        DeactivateRouteCommand request,
        CancellationToken ct)
    {
        var route = await context.Routes
            .FirstOrDefaultAsync(
                r => r.Id == request.RouteId, ct);

        if (route is null)
            throw new NotFoundException("Route", request.RouteId);

        if (!route.IsActive)
            return;

        route.IsActive = false;

        await context.SaveChangesAsync(ct);
    }
}
