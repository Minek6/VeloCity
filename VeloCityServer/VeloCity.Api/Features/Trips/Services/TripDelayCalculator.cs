using VeloCity.Api.Features.Tickets.Services;

namespace VeloCity.Api.Features.Trips.Services;

public static class TripDelayCalculator
{
    public static int? CalculateMinutes(
        DateOnly serviceDate,
        TimeSpan plannedTime,
        DateTime? actualTime)
    {
        if (!actualTime.HasValue)
        {
            return null;
        }

        var plannedAt =
            TicketJourneyTime.GetJourneyTime(
                serviceDate,
                plannedTime);

        var actualLocal =
            TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
                actualTime.Value,
                "Europe/Warsaw");

        return (int)Math.Round(
            (actualLocal - plannedAt).TotalMinutes,
            MidpointRounding.AwayFromZero);
    }
}