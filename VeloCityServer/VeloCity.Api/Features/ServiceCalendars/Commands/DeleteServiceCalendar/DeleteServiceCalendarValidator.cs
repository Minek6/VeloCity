using FluentValidation;

namespace VeloCity.Api.Features.ServiceCalendars
    .Commands.DeleteServiceCalendar;

public class DeleteServiceCalendarValidator
    : AbstractValidator<DeleteServiceCalendarCommand>
{
    public DeleteServiceCalendarValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}