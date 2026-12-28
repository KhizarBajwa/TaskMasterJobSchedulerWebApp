namespace Infrastructure.Exceptions;

internal class InfrastructureException(string? message = null, Exception? inner = null)
    : Exception(message, inner);
