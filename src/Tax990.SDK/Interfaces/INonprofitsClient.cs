using Tax990.SDK.Responses;

namespace Tax990.SDK.Interfaces;

public interface INonprofitsClient
{
    Task<NonprofitsResponse> GetOrganizationDetailsByEINAsync(string ein, CancellationToken cancellationToken = default);
}
