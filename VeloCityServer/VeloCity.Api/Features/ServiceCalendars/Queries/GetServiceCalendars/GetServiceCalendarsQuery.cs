using MediatR;
using VeloCity.Api.Features.ServiceCalendars.DTOs;

namespace VeloCity.Api.Features.ServiceCalendars
    .Queries.GetServiceCalendars;

public record GetServiceCalendarsQuery
    : IRequest<List<ServiceCalendarDto>>;