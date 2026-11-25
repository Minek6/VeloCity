using Microsoft.AspNetCore.Http;

namespace VeloCity.Api.Common.Exceptions;

public class NotFoundException(string entityName, object entityId)
    : AppException(
        $"{entityName} ID {entityId} was not found.",
        StatusCodes.Status404NotFound)
{
    public string EntityName { get; } = entityName;
    public object EntityId { get; } = entityId;
}