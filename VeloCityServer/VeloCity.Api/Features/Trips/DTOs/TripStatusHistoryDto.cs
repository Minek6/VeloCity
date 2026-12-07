namespace VeloCity.Api.Features.Trips.DTOs;

public record TripStatusHistoryDto(
    int Id,
    int TripId,
    string? PreviousStatus,
    string NewStatus,
    int? ChangedByUserId,
    string? ChangedByUserName,
    DateTime ChangedAt,
    string? Reason
);