using System.Net;
using System.Text.Json;
using RichardSzalay.MockHttp;
using Tax990.SDK.Clients;
using Tax990.SDK.Exceptions;
using Tax990.SDK.Helpers;
using Tax990.SDK.Models;
using Tax990.SDK.Requests;
using Tax990.SDK.Responses;
using Tax990.SDK.Serialization;

namespace Tax990.SDK.Tests.Clients;

public class Form990NClientTests
{
    private readonly MockHttpMessageHandler _mockHttp;
    private readonly Form990NClient _client;

    public Form990NClientTests()
    {
        _mockHttp = new MockHttpMessageHandler();
        var httpClient = _mockHttp.ToHttpClient();
        httpClient.BaseAddress = new Uri("http://localhost:9005");
        _client = new Form990NClient(new Tax990HttpClient(httpClient));
    }

    [Fact]
    public async Task CreateAsync_ReturnsSuccessResponse()
    {
        var responseBody = new ApiResponse<SuccessRecord, ErrorRecord>
        {
            StatusCode = 200,
            StatusNm = "Ok",
            StatusMessage = "Success",
            CorrelationId = "test-corr",
            SubmissionId = "sub-001",
            Form990NRecords = new Form990NRecordsEnvelope<SuccessRecord, ErrorRecord>
            {
                SuccessRecords = new List<SuccessRecord>
                {
                    new()
                    {
                        SequenceId = "1",
                        RecordId = "rec-001",
                        BusinessId = "biz-001",
                        RecordStatus = "Created"
                    }
                }
            }
        };

        _mockHttp.When(HttpMethod.Post, "http://localhost:9005/v1/form990n/create")
            .Respond("application/json", JsonSerializer.Serialize(responseBody, JsonOptions.Default));

        var request = new CreateForm990NRequest
        {
            Form990NRecords = new List<Form990NRecord>
            {
                new()
                {
                    Business = new Business { BusinessNm = "Test", EIN = "123456789" },
                    Form990N = new Form990NData { SequenceId = "1", TaxYr = "2024" }
                }
            }
        };

        var result = await _client.CreateAsync(request);

        Assert.Equal(200, result.StatusCode);
        Assert.NotNull(result.Form990NRecords?.SuccessRecords);
        Assert.Single(result.Form990NRecords.SuccessRecords);
        Assert.Equal("rec-001", result.Form990NRecords.SuccessRecords[0].RecordId);
    }

    [Fact]
    public async Task CreateAsync_IncludesIdempotencyKey()
    {
        _mockHttp.When(HttpMethod.Post, "http://localhost:9005/v1/form990n/create")
            .With(req => req.Headers.Contains("idempotency-key"))
            .Respond("application/json", """{"StatusCode":200,"StatusNm":"Ok","StatusMessage":"Success"}""");

        var request = new CreateForm990NRequest { Form990NRecords = new() };
        var result = await _client.CreateAsync(request, "my-key");

        Assert.Equal(200, result.StatusCode);
    }

    [Fact]
    public async Task GetAsync_PassesQueryParameters()
    {
        _mockHttp.When(HttpMethod.Get, "http://localhost:9005/v1/form990n/get*")
            .With(req => req.RequestUri!.Query.Contains("SubmissionId=sub-001"))
            .Respond("application/json", """{"StatusCode":200,"StatusNm":"Ok","StatusMessage":"Success"}""");

        var result = await _client.GetAsync(new GetForm990NParams { SubmissionId = "sub-001" });

        Assert.Equal(200, result.StatusCode);
    }

    [Fact]
    public async Task DeleteAsync_SendsDeleteRequest()
    {
        _mockHttp.When(HttpMethod.Delete, "http://localhost:9005/v1/form990n/delete*")
            .Respond("application/json", """{"StatusCode":200,"StatusNm":"Ok","StatusMessage":"Deleted"}""");

        var result = await _client.DeleteAsync(new DeleteForm990NParams { SubmissionId = "sub-001" });

        Assert.Equal(200, result.StatusCode);
    }

    [Fact]
    public async Task ValidateAsync_JoinsRecordIds()
    {
        _mockHttp.When(HttpMethod.Get, "http://localhost:9005/v1/form990n/validate*")
            .With(req => req.RequestUri!.Query.Contains("RecordIds=rec-001%2Crec-002"))
            .Respond("application/json", """{"StatusCode":200,"StatusNm":"Ok","StatusMessage":"Valid"}""");

        var result = await _client.ValidateAsync(new ValidateForm990NParams
        {
            SubmissionId = "sub-001",
            RecordIds = new List<string> { "rec-001", "rec-002" }
        });

        Assert.Equal(200, result.StatusCode);
    }

    [Fact]
    public async Task StatusAsync_ReturnsFilingStatus()
    {
        _mockHttp.When(HttpMethod.Get, "http://localhost:9005/v1/form990n/status*")
            .Respond("application/json", """
            {
                "StatusCode": 200,
                "StatusNm": "Ok",
                "StatusMessage": "Success",
                "CorrelationId": "corr-001",
                "SubmissionId": "sub-001",
                "Form990NRecords": {
                    "SuccessRecords": [
                        {
                            "SequenceId": "1",
                            "RecordId": "rec-001",
                            "BusinessId": "biz-001",
                            "RecordStatus": "Accepted"
                        }
                    ]
                }
            }
            """);

        var result = await _client.StatusAsync(new StatusParams { SubmissionId = "sub-001" });

        Assert.Equal("Accepted", result.Form990NRecords?.SuccessRecords?[0].RecordStatus);
    }

    [Fact]
    public async Task ErrorResponse_ThrowsValidationException()
    {
        _mockHttp.When(HttpMethod.Post, "http://localhost:9005/v1/form990n/create")
            .Respond(HttpStatusCode.BadRequest, "application/json", """
            {
                "StatusCode": 400,
                "StatusMessage": "Validation failed",
                "CorrelationId": "corr-err",
                "Errors": [
                    {"Classification": "Error", "Code": "F990N001", "Message": "EIN is required", "Field": "EIN"}
                ]
            }
            """);

        var ex = await Assert.ThrowsAsync<ValidationException>(() =>
            _client.CreateAsync(new CreateForm990NRequest { Form990NRecords = new() }));

        Assert.Equal("Validation failed", ex.Message);
        Assert.Single(ex.Errors);
        Assert.Equal("F990N001", ex.Errors[0].Code);
    }

    [Fact]
    public async Task ErrorResponse_ThrowsAuthenticationException()
    {
        _mockHttp.When(HttpMethod.Get, "http://localhost:9005/v1/form990n/get*")
            .Respond(HttpStatusCode.Unauthorized, "application/json", """
            {"StatusCode": 401, "StatusMessage": "Unauthorized"}
            """);

        await Assert.ThrowsAsync<AuthenticationException>(() =>
            _client.GetAsync(new GetForm990NParams { SubmissionId = "sub-001" }));
    }

    [Fact]
    public async Task ErrorResponse_ThrowsRateLimitException()
    {
        _mockHttp.When(HttpMethod.Get, "http://localhost:9005/v1/form990n/list*")
            .Respond(HttpStatusCode.TooManyRequests, "application/json", """
            {"StatusCode": 429, "StatusMessage": "Rate limit exceeded"}
            """);

        await Assert.ThrowsAsync<RateLimitException>(() =>
            _client.ListAsync(new ListForm990NParams { SubmissionId = "sub-001" }));
    }

    [Fact]
    public async Task ErrorResponse_ThrowsServerException()
    {
        _mockHttp.When(HttpMethod.Get, "http://localhost:9005/v1/form990n/get*")
            .Respond(HttpStatusCode.InternalServerError, "application/json", """
            {"StatusCode": 500, "StatusMessage": "Internal Server Error"}
            """);

        await Assert.ThrowsAsync<ServerException>(() =>
            _client.GetAsync(new GetForm990NParams { SubmissionId = "sub-001" }));
    }
}
