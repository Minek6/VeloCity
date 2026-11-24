namespace VeloCity.Admin.Models.Dto;

public record CreateRouteDto(
    int LineId,
    string Name,
    int Direction
);