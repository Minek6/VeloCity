using FluentValidation;

namespace VeloCity.Api.Features.ServiceCalendars
    .Commands.UpdateServiceCalendar;

public class UpdateServiceCalendarValidator
    : AbstractValidator<UpdateServiceCalendarCommand>
{
    public UpdateServiceCalendarValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Podaj nazwę kalendarza.")
            .MaximumLength(100);

        RuleFor(x => x.ValidFrom)
            .NotEmpty();

        RuleFor(x => x.ValidTo)
            .NotEmpty();

        RuleFor(x => x.ValidFrom)
            .LessThanOrEqualTo(x => x.ValidTo)
            .WithMessage(
                "Data rozpoczęcia nie może być późniejsza " +
                "od daty zakończenia.");

        RuleFor(x => x)
            .Must(x =>
                x.Monday ||
                x.Tuesday ||
                x.Wednesday ||
                x.Thursday ||
                x.Friday ||
                x.Saturday ||
                x.Sunday)
            .WithName("Weekdays")
            .WithMessage(
                "Wybierz przynajmniej jeden dzień tygodnia.");
    }
}