using Tax990.SDK.Helpers;
using Tax990.SDK.Interfaces;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Clients;

internal class UtilityClient : IUtilityClient
{
    private const string BasePath = "/v1/utility";
    private readonly Tax990HttpClient _http;

    internal UtilityClient(Tax990HttpClient http)
    {
        _http = http;
    }

    public Task<PingResponse> PingAsync(CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<PingResponse>($"{BasePath}/ping", cancellationToken: cancellationToken);
    }

    public Task<UtilityResponse<List<string>>> GetAllSubmissionIdAsync(CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<UtilityResponse<List<string>>>($"{BasePath}/getAllSubmissionId", cancellationToken: cancellationToken);
    }

    public Task<UtilityResponse<List<string>>> GetSubmissionIdByBusinessIdAsync(string businessId, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?> { ["businessId"] = businessId };
        return _http.GetAsync<UtilityResponse<List<string>>>($"{BasePath}/getSubmissionIdByBusinessId", queryParams, cancellationToken: cancellationToken);
    }

    public Task<UtilityResponse<List<string>>> GetSubmissionIdByRecordIdAsync(string recordId, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?> { ["recordId"] = recordId };
        return _http.GetAsync<UtilityResponse<List<string>>>($"{BasePath}/getSubmissionIdByRecordId", queryParams, cancellationToken: cancellationToken);
    }

    public Task<UtilityResponse<List<string>>> GetRecordIdsAsync(CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<UtilityResponse<List<string>>>($"{BasePath}/getRecordIds", cancellationToken: cancellationToken);
    }

    public Task<UtilityResponse<List<string>>> GetRecordIdBySubmissionIdAsync(string submissionId, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?> { ["submissionId"] = submissionId };
        return _http.GetAsync<UtilityResponse<List<string>>>($"{BasePath}/getRecordIdBySubmissionId", queryParams, cancellationToken: cancellationToken);
    }

    public Task<UtilityResponse<object>> GetRecordDetailBySubmissionIdAsync(string submissionId, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?> { ["submissionId"] = submissionId };
        return _http.GetAsync<UtilityResponse<object>>($"{BasePath}/getRecordDetailBySubmissionId", queryParams, cancellationToken: cancellationToken);
    }

    public Task<UtilityResponse<List<string>>> GetAllBusinessIdAsync(CancellationToken cancellationToken = default)
    {
        return _http.GetAsync<UtilityResponse<List<string>>>($"{BasePath}/getAllBusinessId", cancellationToken: cancellationToken);
    }

    public Task<UtilityResponse<List<string>>> GetBusinessIdBySubmissionIdAsync(string submissionId, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?> { ["submissionId"] = submissionId };
        return _http.GetAsync<UtilityResponse<List<string>>>($"{BasePath}/getBusinessIdBySubmissionId", queryParams, cancellationToken: cancellationToken);
    }
}
