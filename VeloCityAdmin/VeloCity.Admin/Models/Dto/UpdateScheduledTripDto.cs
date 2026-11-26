namespace VeloCity.Admin.Models.Dto;

public record UpdateScheduledTripDto(
    int ServiceCalendarId,
    List<CreateScheduledStopTimeDto> StopTimes
);