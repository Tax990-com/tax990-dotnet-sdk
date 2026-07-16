using Tax990.SDK.Requests;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Interfaces;

/// <summary>
/// Client for checking IRS filing status.
/// </summary>
public interface IFilingStatusClient
{
    /// <summary>
    /// Check IRS filing status for 990-N returns.
    /// </summary>
    Task<ApiResponse<SuccessRecord, ErrorRecord>> GetAsync(StatusParams parameters, CancellationToken cancellationToken = default);
}
