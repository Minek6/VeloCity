using FluentValidation;

namespace VeloCity.Api.Features.Connections
    .Queries.SearchConnections;

public class SearchConnectionsValidator
    : AbstractValidator<SearchConnectionsQuery>
{
    public SearchConnectionsValidator()
    {
        RuleFor(x => x.FromStopId)
            .GreaterThan(0);

        RuleFor(x => x.ToStopId)
            .GreaterThan(0)
            .NotEqual(x => x.FromStopId)
            .WithMessage(
                "Wybierz dwa różne przystanki.");

        RuleFor(x => x.Date)
            .GreaterThan(DateOnly.MinValue)
            .LessThan(DateOnly.MaxValue.AddDays(-1));
    }
}