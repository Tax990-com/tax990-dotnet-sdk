using Tax990.SDK.Requests;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Interfaces;

/// <summary>
/// Client for organization-related queries.
/// </summary>
public interface IOrganizationClient
{
    /// <summary>
    /// List organizations by submission or business ID.
    /// </summary>
    Task<ApiResponse<GetSuccessRecord, ErrorRecord>> ListAsync(ListForm990NParams parameters, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get organization details.
    /// </summary>
    Task<ApiResponse<GetSuccessRecord, ErrorRecord>> GetAsync(GetForm990NParams parameters, CancellationToken cancellationToken = default);
}
