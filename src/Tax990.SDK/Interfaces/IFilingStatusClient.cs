using Tax990.SDK.Requests;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Interfaces;

public interface IFilingStatusClient
{
    Task<ApiResponse<SuccessRecord, ErrorRecord>> GetAsync(StatusParams parameters, CancellationToken cancellationToken = default);
}
