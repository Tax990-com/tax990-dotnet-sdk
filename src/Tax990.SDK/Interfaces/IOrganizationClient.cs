using Tax990.SDK.Requests;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Interfaces;

public interface IOrganizationClient
{
    Task<ApiResponse<GetSuccessRecord, ErrorRecord>> ListAsync(ListForm990NParams parameters, CancellationToken cancellationToken = default);
    Task<ApiResponse<GetSuccessRecord, ErrorRecord>> GetAsync(GetForm990NParams parameters, CancellationToken cancellationToken = default);
}
