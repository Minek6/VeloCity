namespace VeloCity.Api.Common.Exceptions;

public class ForbiddenAccessException(string message)
    : Exception(message);