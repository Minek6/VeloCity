using VeloCity.Api.Features.Tickets.Services;

namespace VeloCity.Api.Features.Tickets.DTOs;

public record TicketDto(
    int Id,
    string TicketTypeName,
    decimal Price,
    DateTime PurchasedAt,
    DateTime? ValidFrom,
    DateTime? ValidTo,
    int? VehicleId,
    bool IsValidated,

    // Dane wybranego połączenia
    int? ScheduledTripId = null,
    int? ExternalRunId = null,
    DateOnly? ServiceDate = null,
    int? StartStopId = null,
    string? StartStopName = null,
    int? EndStopId = null,
    string? EndStopName = null,
    string? LineNumber = null,
    TimeSpan? DepartureTime = null,
    TimeSpan? ArrivalTime = null,
    bool IsTripCancelled = false,
    decimal? RefundAmount = null,
    DateTime? RefundedAt = null

)
{
    public bool HasJourneyEnded
    {
        get
        {
            if (!ScheduledTripId.HasValue)
                return false;

            if (!ServiceDate.HasValue ||
                !ArrivalTime.HasValue)
            {
                return true;
            }

            var arrivalAt =
                TicketJourneyTime.GetJourneyTime(
                    ServiceDate.Value,
                    ArrivalTime.Value);

            return arrivalAt <=
                TicketJourneyTime.GetWarsawNow();
        }
    }

    public bool IsExpired =>
        HasJourneyEnded ||
        (ValidTo.HasValue &&
         ValidTo.Value <= DateTime.UtcNow);
        
    public bool IsRefunded => RefundedAt.HasValue;
}
