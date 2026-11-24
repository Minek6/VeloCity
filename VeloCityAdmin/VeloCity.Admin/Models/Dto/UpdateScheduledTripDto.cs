namespace VeloCity.Admin.Models.Dto;

public record UpdateScheduledTripDto(
    List<CreateScheduledStopTimeDto> StopTimes
);