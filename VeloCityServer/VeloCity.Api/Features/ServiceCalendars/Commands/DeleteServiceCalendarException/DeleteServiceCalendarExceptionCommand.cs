using MediatR;

namespace VeloCity.Api.Features.ServiceCalendars
    .Commands.DeleteServiceCalendarException;

public record DeleteServiceCalendarExceptionCommand(
    int ServiceCalendarId,
    int ExceptionId
) : IRequest;