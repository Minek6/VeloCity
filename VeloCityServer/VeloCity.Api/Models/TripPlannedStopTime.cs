namespace VeloCity.Api.Models;

public class TripPlannedStopTime
{
    public int Id { get; set; }

    public int TripId { get; set; }

    public int RouteStopId { get; set; }

    public int Sequence { get; set; }

    public TimeSpan PlannedArrivalTime { get; set; }

    public TimeSpan PlannedDepartureTime { get; set; }

    public virtual Trip Trip { get; set; } = null!;

    public virtual RouteStop RouteStop { get; set; } = null!;

    public virtual TripActualStopTime? ActualStopTime { get; set; }
}