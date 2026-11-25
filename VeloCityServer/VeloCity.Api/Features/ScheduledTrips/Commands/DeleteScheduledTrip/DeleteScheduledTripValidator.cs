using FluentValidation;

namespace VeloCity.Api.Features.ScheduledTrips
    .Commands.DeleteScheduledTrip;

public class DeleteScheduledTripValidator
    : AbstractValidator<DeleteScheduledTripCommand>
{
    public DeleteScheduledTripValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);
    }
}