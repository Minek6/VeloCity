using MediatR;
using VeloCity.Api.Features.ScheduledTrips
    .Commands.CreateScheduledTrip;

namespace VeloCity.Api.Features.ScheduledTrips
    .Commands.UpdateScheduledTrip;

public record UpdateScheduledTripCommand(
    int Id,
    int ServiceCalendarId,
    List<CreateScheduledStopTimeDto> StopTimes
) : IRequest;