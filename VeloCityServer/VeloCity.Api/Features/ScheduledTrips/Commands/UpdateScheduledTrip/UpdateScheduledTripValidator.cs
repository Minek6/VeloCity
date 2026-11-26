using FluentValidation;

namespace VeloCity.Api.Features.ScheduledTrips
    .Commands.UpdateScheduledTrip;

public class UpdateScheduledTripValidator
    : AbstractValidator<UpdateScheduledTripCommand>
{
    public UpdateScheduledTripValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.ServiceCalendarId)
            .GreaterThan(0)
            .WithMessage("Wybierz poprawny kalendarz.");

        RuleFor(x => x.StopTimes)
            .NotNull()
            .NotEmpty()
            .WithMessage(
                "Lista czasów nie może być pusta.");

        RuleFor(x => x.StopTimes)
            .Must(x => x == null ||
                x.Select(st => st.RouteStopId)
                    .Distinct().Count() == x.Count)
            .WithMessage(
                "Pozycje przystanków nie mogą się powtarzać.");

        RuleForEach(x => x.StopTimes)
            .ChildRules(stop =>
            {
                stop.RuleFor(x => x.RouteStopId)
                    .GreaterThan(0);

                stop.RuleFor(x => x.ArrivalTime)
                    .GreaterThanOrEqualTo(TimeSpan.Zero)
                    .LessThan(TimeSpan.FromHours(48));

                stop.RuleFor(x => x.DepartureTime)
                    .GreaterThanOrEqualTo(x => x.ArrivalTime)
                    .WithMessage(
                        "Odjazd nie może być wcześniejszy od przyjazdu.");

                stop.RuleFor(x => x.DepartureTime)
                    .LessThan(TimeSpan.FromHours(48));
            });
    }
}