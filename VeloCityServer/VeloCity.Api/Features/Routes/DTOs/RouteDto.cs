namespace VeloCity.Api.Features.Routes.DTOs;

public record RouteDto(
    int Id,
    int LineId,
    string Name,
    int Direction,
    int? ExternalVariantId,
    bool IsActive,
    int StopsCount
);
