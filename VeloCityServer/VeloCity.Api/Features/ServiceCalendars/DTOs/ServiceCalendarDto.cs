namespace VeloCity.Api.Features.ServiceCalendars.DTOs;

public record ServiceCalendarDto(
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
);