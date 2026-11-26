using VeloCity.Api.Models;

namespace VeloCity.Api.Features.ServiceCalendars.Services;

public static class ServiceCalendarHelper
{
    public static bool IsOperating(
        ServiceCalendar calendar,
        DateOnly date)
    {
        var exception = calendar.Exceptions
            .FirstOrDefault(e => e.Date == date);

        if (exception is not null)
            return exception.IsAdded;

        if (date < calendar.ValidFrom ||
            date > calendar.ValidTo)
        {
            return false;
        }

        return date.DayOfWeek switch
        {
            DayOfWeek.Monday => calendar.Monday,
            DayOfWeek.Tuesday => calendar.Tuesday,
            DayOfWeek.Wednesday => calendar.Wednesday,
            DayOfWeek.Thursday => calendar.Thursday,
            DayOfWeek.Friday => calendar.Friday,
            DayOfWeek.Saturday => calendar.Saturday,
            DayOfWeek.Sunday => calendar.Sunday,
            _ => false
        };
    }
}