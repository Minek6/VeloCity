namespace VeloCity.Admin.Models.Dto;

public record CreateServiceCalendarExceptionDto(
    DateOnly Date,
    bool IsAdded
);