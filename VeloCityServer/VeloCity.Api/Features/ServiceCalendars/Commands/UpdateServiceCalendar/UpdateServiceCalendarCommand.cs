using MediatR;

namespace VeloCity.Api.Features.ServiceCalendars
    .Commands.UpdateServiceCalendar;

public record UpdateServiceCalendarCommand(
    int Id,
    string Name,
    DateOnly ValidFrom,
    DateOnly ValidTo,
    bool Monday,
    bool Tuesday,
    bool Wednesday,
    bool Thursday,
    bool Friday,
    bool Saturday,
    bool Sunday
) : IRequest;