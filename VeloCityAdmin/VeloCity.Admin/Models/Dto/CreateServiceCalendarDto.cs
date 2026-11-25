namespace VeloCity.Admin.Models.Dto;

public record CreateServiceCalendarDto(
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