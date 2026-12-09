using VeloCity.Api.Models.Enums;

namespace VeloCity.Api.Models;

public class Trip
{
    public int Id { get; set; }

    public int ScheduledTripId { get; set; }

    public int VehicleId { get; set; }

    public int DriverId { get; set; }

    public DateOnly Date { get; set; }

    public TripStatus Status { get; set; } = TripStatus.Scheduled;

    public bool IsActive { get; set; }

    public DateTime? ActualStartAt { get; set; }

    public DateTime? ActualEndAt { get; set; }

    public virtual ScheduledTrip ScheduledTrip { get; set; } = null!;

    public virtual Vehicle Vehicle { get; set; } = null!;

    public virtual User Driver { get; set; } = null!;

    public virtual ICollection<TripStatusHistory> StatusHistory
        { get; set; } = new List<TripStatusHistory>();

    public virtual ICollection<TripPlannedStopTime> PlannedStopTimes
        { get; set; } = new List<TripPlannedStopTime>();
}