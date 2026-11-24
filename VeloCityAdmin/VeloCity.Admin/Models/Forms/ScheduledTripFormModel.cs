using System.ComponentModel.DataAnnotations;

namespace VeloCity.Admin.Models.Forms;

public class ScheduledTripFormModel
{
    [Range(1, int.MaxValue,
        ErrorMessage = "Wybierz linię.")]
    public int LineId { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Wybierz wariant trasy.")]
    public int RouteId { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Wybierz kalendarz.")]
    public int ServiceCalendarId { get; set; }

    public List<ScheduledStopTimeFormModel> StopTimes
        { get; set; } = new();
}

public class ScheduledStopTimeFormModel
{
    public int RouteStopId { get; set; }

    public string StopName { get; set; } = string.Empty;

    public int Sequence { get; set; }

    public string ArrivalTime { get; set; } = string.Empty;

    public string DepartureTime { get; set; } = string.Empty;
}