namespace VeloCity.Admin.Models.Dto;

public record CreateTripDto(
    int ScheduledTripId,
    int VehicleId,
    int DriverId,
    DateOnly Date
);