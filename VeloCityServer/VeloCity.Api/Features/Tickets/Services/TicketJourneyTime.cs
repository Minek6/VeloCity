namespace VeloCity.Api.Features.Tickets.Services;

public static class TicketJourneyTime
{
    public static DateTime GetWarsawNow()
    {
        return TimeZoneInfo
            .ConvertTimeBySystemTimeZoneId(
                DateTimeOffset.UtcNow,
                "Europe/Warsaw")
            .DateTime;
    }

    public static DateTime GetJourneyTime(
        DateOnly serviceDate,
        TimeSpan time)
    {
        return serviceDate
            .ToDateTime(TimeOnly.MinValue)
            .Add(time);
    }
}