namespace VeloCity.Api.Features.Connections.DTOs;

public record ConnectionDto(
    int ScheduledTripId,
    int RouteId,
    int LineId,
    string LineNumber,
    string RouteName,
    int? ExternalRunId,
    int? ExternalVariantId,
    int FromStopId,
    string FromStopName,
    int ToStopId,
    string ToStopName,
    string DepartureTime,
    string ArrivalTime,
    DateTime DepartureAt,
    DateTime ArrivalAt,
    double DurationMinutes,
    DateOnly ServiceDate,
    bool DeparturePendingAfterPlan
);