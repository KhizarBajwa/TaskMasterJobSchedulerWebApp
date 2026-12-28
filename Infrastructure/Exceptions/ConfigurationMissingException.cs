namespace Infrastructure.Exceptions;

public class ConfigurationMissingException(string message, Exception? inner = null)
    : InvalidOperationException(message, inner);
