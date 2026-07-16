using Tax990.SDK.Exceptions;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Tests.Exceptions;

public class ExceptionTests
{
    [Fact]
    public void Tax990Exception_CarriesAllProperties()
    {
        var ex = new Tax990Exception("fail", "ERR", 500, "corr-123");

        Assert.Equal("fail", ex.Message);
        Assert.Equal("ERR", ex.Code);
        Assert.Equal(500, ex.HttpStatusCode);
        Assert.Equal("corr-123", ex.CorrelationId);
    }

    [Fact]
    public void AuthenticationException_HasCorrectDefaults()
    {
        var ex = new AuthenticationException("Unauthorized", "corr-001");

        Assert.Equal("AUTH_ERROR", ex.Code);
        Assert.Equal(401, ex.HttpStatusCode);
        Assert.Equal("corr-001", ex.CorrelationId);
    }

    [Fact]
    public void ValidationException_CarriesErrors()
    {
        var errors = new List<StructuredError>
        {
            new() { Code = "F990N001", Message = "EIN required", Field = "EIN" }
        };

        var ex = new ValidationException("Validation failed", errors, "corr-002");

        Assert.Equal("VALIDATION_ERROR", ex.Code);
        Assert.Equal(400, ex.HttpStatusCode);
        Assert.Single(ex.Errors);
        Assert.Equal("F990N001", ex.Errors[0].Code);
    }

    [Fact]
    public void RateLimitException_Has429Status()
    {
        var ex = new RateLimitException("Too many requests");
        Assert.Equal(429, ex.HttpStatusCode);
        Assert.Equal("RATE_LIMIT_ERROR", ex.Code);
    }

    [Fact]
    public void ApiNotFoundException_Has404Status()
    {
        var ex = new ApiNotFoundException("Not found");
        Assert.Equal(404, ex.HttpStatusCode);
        Assert.Equal("NOT_FOUND", ex.Code);
    }

    [Fact]
    public void ServerException_CarriesStatusCode()
    {
        var ex = new ServerException("Internal error", 503, "corr-003");
        Assert.Equal(503, ex.HttpStatusCode);
        Assert.Equal("SERVER_ERROR", ex.Code);
    }

    [Fact]
    public void Tax990Exception_SupportsInnerException()
    {
        var inner = new InvalidOperationException("inner");
        var ex = new Tax990Exception("outer", "ERR", 500, innerException: inner);

        Assert.Same(inner, ex.InnerException);
    }
}
