using Tax990.SDK.Helpers;
using Tax990.SDK.Interfaces;
using Tax990.SDK.Requests;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Clients;

internal class OrganizationClient : IOrganizationClient
{
    private const string BasePath = "/v1/form990n";
    private readonly Tax990HttpClient _http;

    internal OrganizationClient(Tax990HttpClient http)
    {
        _http = http;
    }

    public Task<ApiResponse<GetSuccessRecord, ErrorRecord>> ListAsync(ListForm990NParams parameters, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["SubmissionId"] = parameters.SubmissionId,
            ["BusinessId"] = parameters.BusinessId
        };
        return _http.GetAsync<ApiResponse<GetSuccessRecord, ErrorRecord>>($"{BasePath}/list", queryParams, cancellationToken: cancellationToken);
    }

    public Task<ApiResponse<GetSuccessRecord, ErrorRecord>> GetAsync(GetForm990NParams parameters, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["SubmissionId"] = parameters.SubmissionId,
            ["RecordId"] = parameters.RecordId
        };
        return _http.GetAsync<ApiResponse<GetSuccessRecord, ErrorRecord>>($"{BasePath}/get", queryParams, cancellationToken: cancellationToken);
    }
}
