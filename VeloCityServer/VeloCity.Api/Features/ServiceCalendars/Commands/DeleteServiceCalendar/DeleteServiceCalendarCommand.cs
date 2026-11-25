using MediatR;

namespace VeloCity.Api.Features.ServiceCalendars
    .Commands.DeleteServiceCalendar;

public record DeleteServiceCalendarCommand(
    int Id
) : IRequest;