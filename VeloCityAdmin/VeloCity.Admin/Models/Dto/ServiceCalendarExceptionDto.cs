namespace VeloCity.Admin.Models.Dto;

public record ServiceCalendarExceptionDto(
    int Id,
    int ServiceCalendarId,
    DateOnly Date,
    bool IsAdded
);