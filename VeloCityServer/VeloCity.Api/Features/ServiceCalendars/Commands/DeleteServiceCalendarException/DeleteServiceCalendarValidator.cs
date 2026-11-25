using FluentValidation;

namespace VeloCity.Api.Features.ServiceCalendars
    .Commands.DeleteServiceCalendarException;

public class DeleteServiceCalendarExceptionValidator
    : AbstractValidator<DeleteServiceCalendarExceptionCommand>
{
    public DeleteServiceCalendarExceptionValidator()
    {
        RuleFor(x => x.ServiceCalendarId)
            .GreaterThan(0);

        RuleFor(x => x.ExceptionId)
            .GreaterThan(0);
    }
}