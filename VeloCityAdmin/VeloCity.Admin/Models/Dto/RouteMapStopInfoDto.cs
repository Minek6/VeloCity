namespace VeloCity.Admin.Models.Dto;

public record RouteMapStopInfoDto(
    int RouteStopId,
    string StopName,
    string ArrivalTime,
    string DepartureTime
);