using Tax990.SDK.Helpers;
using Tax990.SDK.Interfaces;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Clients;

internal class NonprofitsClient : INonprofitsClient
{
    private const string BasePath = "/v1/nonprofits";
    private readonly Tax990HttpClient _http;

    internal NonprofitsClient(Tax990HttpClient http)
    {
        _http = http;
    }

    public Task<NonprofitsResponse> GetOrganizationDetailsByEINAsync(string ein, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?> { ["ein"] = ein };
        return _http.GetAsync<NonprofitsResponse>($"{BasePath}/getOrganizationDetailsByEIN", queryParams, cancellationToken: cancellationToken);
    }
}
