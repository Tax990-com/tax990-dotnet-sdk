using Tax990.SDK.Exceptions;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Tests.Exceptions;

public class ExceptionTests
{
    [Fact]
    public void AuthenticationException_SetsCorrectProperties()
    {
        var ex = new AuthenticationException("Auth failed", "corr-123");
        Assert.Equal("AUTH_ERROR", ex.Code);
        Assert.Equal(401, ex.HttpStatusCode);
        Assert.Equal("corr-123", ex.CorrelationId);
        Assert.Equal("Auth failed", ex.Message);
    }

    [Fact]
    public void ValidationException_ContainsErrors()
    {
        var errors = new List<StructuredError>
        {
            new() { Code = "REQUIRED", Field = "EIN", Message = "EIN is required" }
        };
        var ex = new ValidationException("Validation failed", errors);
        Assert.Equal("VALIDATION_ERROR", ex.Code);
        Assert.Equal(400, ex.HttpStatusCode);
        Assert.Single(ex.Errors);
        Assert.Equal("EIN", ex.Errors[0].Field);
    }

    [Fact]
    public void RateLimitException_SetsCorrectProperties()
    {
        var ex = new RateLimitException("Too many requests");
        Assert.Equal("RATE_LIMIT_ERROR", ex.Code);
        Assert.Equal(429, ex.HttpStatusCode);
    }

    [Fact]
    public void ApiNotFoundException_SetsCorrectProperties()
    {
        var ex = new ApiNotFoundException("Not found");
        Assert.Equal("NOT_FOUND", ex.Code);
        Assert.Equal(404, ex.HttpStatusCode);
    }

    [Fact]
    public void ServerException_SetsCorrectProperties()
    {
        var ex = new ServerException("Server error", 503);
        Assert.Equal("SERVER_ERROR", ex.Code);
        Assert.Equal(503, ex.HttpStatusCode);
    }
}
