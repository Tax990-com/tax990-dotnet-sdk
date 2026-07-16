using Tax990.SDK.Responses;

namespace Tax990.SDK.Exceptions;

/// <summary>
/// Base exception for all Tax990 SDK errors.
/// </summary>
public class Tax990Exception : Exception
{
    /// <summary>
    /// Error code identifying the type of error.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// HTTP status code from the API response, if applicable.
    /// </summary>
    public int? HttpStatusCode { get; }

    /// <summary>
    /// Correlation ID for request tracing.
    /// </summary>
    public string? CorrelationId { get; }

    public Tax990Exception(string message, string code, int? httpStatusCode = null, string? correlationId = null, Exception? innerException = null)
        : base(message, innerException)
    {
        Code = code;
        HttpStatusCode = httpStatusCode;
        CorrelationId = correlationId;
    }
}

/// <summary>
/// Thrown when authentication fails (401).
/// </summary>
public class AuthenticationException : Tax990Exception
{
    public AuthenticationException(string message, string? correlationId = null, Exception? innerException = null)
        : base(message, "AUTH_ERROR", 401, correlationId, innerException) { }
}

/// <summary>
/// Thrown when request validation fails (400).
/// </summary>
public class ValidationException : Tax990Exception
{
    /// <summary>
    /// Structured validation errors from the API.
    /// </summary>
    public IReadOnlyList<StructuredError> Errors { get; }

    public ValidationException(string message, IReadOnlyList<StructuredError> errors, string? correlationId = null, Exception? innerException = null)
        : base(message, "VALIDATION_ERROR", 400, correlationId, innerException)
    {
        Errors = errors;
    }
}

/// <summary>
/// Thrown when the API rate limit is exceeded (429).
/// </summary>
public class RateLimitException : Tax990Exception
{
    public RateLimitException(string message, string? correlationId = null, Exception? innerException = null)
        : base(message, "RATE_LIMIT_ERROR", 429, correlationId, innerException) { }
}

/// <summary>
/// Thrown when the requested resource is not found (404).
/// </summary>
public class ApiNotFoundException : Tax990Exception
{
    public ApiNotFoundException(string message, string? correlationId = null, Exception? innerException = null)
        : base(message, "NOT_FOUND", 404, correlationId, innerException) { }
}

/// <summary>
/// Thrown when the API returns a server error (5xx).
/// </summary>
public class ServerException : Tax990Exception
{
    public ServerException(string message, int httpStatusCode, string? correlationId = null, Exception? innerException = null)
        : base(message, "SERVER_ERROR", httpStatusCode, correlationId, innerException) { }
}
