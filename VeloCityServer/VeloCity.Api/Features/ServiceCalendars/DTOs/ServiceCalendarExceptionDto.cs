namespace VeloCity.Api.Features.ServiceCalendars.DTOs;

public record ServiceCalendarExceptionDto(
    int Id,
    int ServiceCalendarId,
    DateOnly Date,
    bool IsAdded
);