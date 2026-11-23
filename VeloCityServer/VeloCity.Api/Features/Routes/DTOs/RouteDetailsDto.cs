namespace VeloCity.Api.Features.Routes.DTOs;

public record RouteDetailsDto(
    int Id,
    int LineId,
    string Name,
    int Direction,
    int? ExternalVariantId,
    bool IsActive,
    List<RouteStopDto> Stops
);

public record RouteStopDto(
    int Id,
    int StopId,
    string StopName,
    int Sequence
);
