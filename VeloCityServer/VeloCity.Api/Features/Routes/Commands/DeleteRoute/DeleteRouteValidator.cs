using FluentValidation;

namespace VeloCity.Api.Features.Routes.Commands.DeleteRoute;

public class DeleteRouteValidator
    : AbstractValidator<DeleteRouteCommand>
{
    public DeleteRouteValidator()
    {
        RuleFor(x => x.RouteId)
            .GreaterThan(0);
    }
}