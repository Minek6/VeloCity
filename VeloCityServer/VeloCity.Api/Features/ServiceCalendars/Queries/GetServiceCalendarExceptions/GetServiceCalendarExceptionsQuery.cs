using MediatR;
using VeloCity.Api.Features.ServiceCalendars.DTOs;

namespace VeloCity.Api.Features.ServiceCalendars
    .Queries.GetServiceCalendarExceptions;

public record GetServiceCalendarExceptionsQuery(
    int ServiceCalendarId
) : IRequest<List<ServiceCalendarExceptionDto>>;