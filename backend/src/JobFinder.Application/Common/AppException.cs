namespace JobFinder.Application.Common;

/// <summary>Expected failures whose message is safe to show to the client. The API maps each type to a status code.</summary>
public abstract class AppException(string message) : Exception(message);

public sealed class BusinessRuleException(string message) : AppException(message);
public sealed class UnauthorizedException(string message) : AppException(message);
public sealed class ForbiddenException(string message) : AppException(message);
public sealed class NotFoundException(string message) : AppException(message);
public sealed class ConflictException(string message) : AppException(message);
public sealed class ServiceUnavailableException(string message) : AppException(message);
