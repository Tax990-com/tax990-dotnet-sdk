using Tax990.SDK.Helpers;
using Tax990.SDK.Interfaces;
using Tax990.SDK.Requests;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Clients;

internal class FilingStatusClient : IFilingStatusClient
{
    private const string BasePath = "/v1/form990n";
    private readonly Tax990HttpClient _http;

    internal FilingStatusClient(Tax990HttpClient http)
    {
        _http = http;
    }

    public Task<ApiResponse<SuccessRecord, ErrorRecord>> GetAsync(StatusParams parameters, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["SubmissionId"] = parameters.SubmissionId,
            ["RecordIds"] = parameters.RecordIds != null ? string.Join(",", parameters.RecordIds) : null
        };
        return _http.GetAsync<ApiResponse<SuccessRecord, ErrorRecord>>($"{BasePath}/status", queryParams, cancellationToken: cancellationToken);
    }
}
