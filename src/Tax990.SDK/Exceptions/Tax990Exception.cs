using Tax990.SDK.Responses;

namespace Tax990.SDK.Exceptions;

public class Tax990Exception : Exception
{
    public string Code { get; }
    public int? HttpStatusCode { get; }
    public string? CorrelationId { get; }

    public Tax990Exception(string message, string code, int? httpStatusCode = null, string? correlationId = null, Exception? innerException = null)
        : base(message, innerException)
    {
        Code = code;
        HttpStatusCode = httpStatusCode;
        CorrelationId = correlationId;
    }
}

public class AuthenticationException : Tax990Exception
{
    public AuthenticationException(string message, string? correlationId = null, Exception? innerException = null)
        : base(message, "AUTH_ERROR", 401, correlationId, innerException) { }
}

public class ValidationException : Tax990Exception
{
    public IReadOnlyList<StructuredError> Errors { get; }

    public ValidationException(string message, IReadOnlyList<StructuredError> errors, string? correlationId = null, Exception? innerException = null)
        : base(message, "VALIDATION_ERROR", 400, correlationId, innerException)
    {
        Errors = errors;
    }
}

public class RateLimitException : Tax990Exception
{
    public RateLimitException(string message, string? correlationId = null, Exception? innerException = null)
        : base(message, "RATE_LIMIT_ERROR", 429, correlationId, innerException) { }
}

public class ApiNotFoundException : Tax990Exception
{
    public ApiNotFoundException(string message, string? correlationId = null, Exception? innerException = null)
        : base(message, "NOT_FOUND", 404, correlationId, innerException) { }
}

public class ServerException : Tax990Exception
{
    public ServerException(string message, int httpStatusCode, string? correlationId = null, Exception? innerException = null)
        : base(message, "SERVER_ERROR", httpStatusCode, correlationId, innerException) { }
}
