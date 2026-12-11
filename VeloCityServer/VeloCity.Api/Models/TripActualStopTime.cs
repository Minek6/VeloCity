namespace VeloCity.Api.Models;

public class TripActualStopTime
{
    public int TripPlannedStopTimeId { get; set; }

    public DateTime? ActualArrivalAt { get; set; }

    public DateTime? ActualDepartureAt { get; set; }

    public virtual TripPlannedStopTime PlannedStopTime
        { get; set; } = null!;
}