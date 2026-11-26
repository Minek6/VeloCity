using MediatR;
using Microsoft.EntityFrameworkCore;
using VeloCity.Api.Common.Exceptions;
using VeloCity.Api.Models;
using VeloCity.Api.Models.Data;
using VeloCity.Api.Features.ServiceCalendars.Services;

namespace VeloCity.Api.Features.ServiceCalendars
    .Commands.UpdateServiceCalendar;

public class UpdateServiceCalendarHandler(
    ApplicationDbContext context)
    : IRequestHandler<UpdateServiceCalendarCommand>
{
    public async Task Handle(
        UpdateServiceCalendarCommand request,
        CancellationToken ct)
    {
        var calendar = await context.ServiceCalendars
            .Include(c => c.Exceptions)
            .FirstOrDefaultAsync(
                c => c.Id == request.Id,
                ct);

        if (calendar is null)
        {
            throw new NotFoundException(
                "ServiceCalendar", request.Id);
        }

        // Czy zmiana jedynie rozszerza kursowanie?
        var isOnlyExpansion =
            request.ValidFrom <= calendar.ValidFrom &&
            request.ValidTo >= calendar.ValidTo &&

            (!calendar.Monday || request.Monday) &&
            (!calendar.Tuesday || request.Tuesday) &&
            (!calendar.Wednesday || request.Wednesday) &&
            (!calendar.Thursday || request.Thursday) &&
            (!calendar.Friday || request.Friday) &&
            (!calendar.Saturday || request.Saturday) &&
            (!calendar.Sunday || request.Sunday);

        // Sprawdzamy powiązania wyłącznie wtedy,
        // gdy zmiana może ograniczyć kursowanie.
        if (!isOnlyExpansion)
        {
            var proposedCalendar = new ServiceCalendar
            {
                ValidFrom = request.ValidFrom,
                ValidTo = request.ValidTo,

                Monday = request.Monday,
                Tuesday = request.Tuesday,
                Wednesday = request.Wednesday,
                Thursday = request.Thursday,
                Friday = request.Friday,
                Saturday = request.Saturday,
                Sunday = request.Sunday,

                Exceptions = calendar.Exceptions
            };

            var warsawNow = TimeZoneInfo
                .ConvertTimeBySystemTimeZoneId(
                    DateTimeOffset.UtcNow,
                    "Europe/Warsaw");

            var today = DateOnly.FromDateTime(
                warsawNow.DateTime);

            var yesterday = today.AddDays(-1);

            var midnight = TimeSpan.FromHours(24);

            var scheduledTrips = context.ScheduledTrips
                .Where(st =>
                    st.ServiceCalendarId == calendar.Id);

            // Bilety na bieżące i przyszłe podróże.
            // Uwzględniamy również wczorajsze kursy nocne.
            var ticketDates = await (
                from ticket in context.Tickets
                join trip in scheduledTrips
                    on ticket.ScheduledTripId
                    equals (int?)trip.Id

                where
                    ticket.ServiceDate == null ||

                    ticket.ServiceDate >= today ||

                    (ticket.ServiceDate == yesterday &&
                     trip.StopTimes.Any(st =>
                         st.ArrivalTime >= midnight ||
                         st.DepartureTime >= midnight))

                select ticket.ServiceDate
            )
            .Distinct()
            .ToListAsync(ct);

            foreach (var date in ticketDates)
            {
                if (!date.HasValue)
                {
                    throw new ConflictException(
                        "Powiązany bilet nie posiada " +
                        "daty podróży.");
                }

                if (!ServiceCalendarHelper.IsOperating(
                        proposedCalendar,
                        date.Value))
                {
                    throw new ConflictException(
                        "Nie można zmienić kalendarza. " +
                        "Istnieją zakupione bilety na dzień " +
                        $"{date.Value:dd.MM.yyyy}.");
                }
            }

            // Sprawdzenie bieżących i przyszłych
            // realizacji kursów.
            var tripDates = await (
                from scheduledTrip in scheduledTrips
                from trip in scheduledTrip.Trips

                where
                    trip.Date >= today ||

                    (trip.Date == yesterday &&
                     scheduledTrip.StopTimes.Any(st =>
                         st.ArrivalTime >= midnight ||
                         st.DepartureTime >= midnight))

                select trip.Date
            )
            .Distinct()
            .ToListAsync(ct);

            foreach (var date in tripDates)
            {
                if (!ServiceCalendarHelper.IsOperating(
                        proposedCalendar,
                        date))
                {
                    throw new ConflictException(
                        "Nie można zmienić kalendarza. " +
                        "Istnieje realizacja kursu na dzień " +
                        $"{date:dd.MM.yyyy}.");
                }
            }
        }

        // Zapisanie nowych ustawień kalendarza.
        calendar.Name = request.Name.Trim();

        calendar.ValidFrom = request.ValidFrom;
        calendar.ValidTo = request.ValidTo;

        calendar.Monday = request.Monday;
        calendar.Tuesday = request.Tuesday;
        calendar.Wednesday = request.Wednesday;
        calendar.Thursday = request.Thursday;
        calendar.Friday = request.Friday;
        calendar.Saturday = request.Saturday;
        calendar.Sunday = request.Sunday;

        await context.SaveChangesAsync(ct);
    }
}