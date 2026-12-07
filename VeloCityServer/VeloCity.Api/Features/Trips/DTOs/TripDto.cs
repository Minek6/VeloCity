namespace VeloCity.Api.Features.Trips.DTOs;

public record TripDto(
    int Id,
    int? ScheduledTripId,
    int LineId,
    string LineName,
    int? RouteId,
    string? RouteName,
    int VehicleId,
    string VehicleSideNumber,
    int DriverId,
    string DriverName,
    DateOnly Date,
    string Status,
    bool IsActive,
    TimeSpan? PlannedDepartureTime,
    TimeSpan? PlannedArrivalTime,
    DateTime? ActualStartAt,
    DateTime? ActualEndAt
);