using VeloCity.Api.Features.Tickets.Services;
using VeloCity.Api.Models.Enums;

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
    DateTime? RefundedAt = null,

    TripStatus? RealizationStatus = null,
    DateTime? ActualDestinationArrivalAt = null,
    string? CancellationReason = null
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

            if (IsTripCancelled ||
                RealizationStatus == TripStatus.Completed ||
                RealizationStatus == TripStatus.Cancelled)
            {
                return true;
            }

            if (ActualDestinationArrivalAt.HasValue)
            {
                return ActualDestinationArrivalAt.Value
                    <= DateTime.UtcNow;
            }

            if (RealizationStatus == TripStatus.InProgress)
            {
                return false;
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

    public bool IsRefunded =>
        RefundedAt.HasValue;
}