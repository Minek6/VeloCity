using FluentValidation;

namespace VeloCity.Api.Features.Routes.Commands.UpdateRoute;

public class UpdateRouteValidator
    : AbstractValidator<UpdateRouteCommand>
{
    public UpdateRouteValidator()
    {
        RuleFor(x => x.RouteId)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage(
                "Nazwa wariantu nie może być pusta.")
            .MaximumLength(150)
            .WithMessage(
                "Nazwa wariantu nie może przekraczać 150 znaków.");

        RuleFor(x => x.Direction)
            .InclusiveBetween(0, 1)
            .WithMessage(
                "Kierunek musi posiadać wartość 0 lub 1.");
    }
}