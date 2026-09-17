using Tax990.SDK.Responses;

namespace Tax990.SDK.Interfaces;

public interface IUtilityClient
{
    Task<PingResponse> PingAsync(CancellationToken cancellationToken = default);
    Task<UtilityResponse<List<string>>> GetAllSubmissionIdAsync(CancellationToken cancellationToken = default);
    Task<UtilityResponse<List<string>>> GetSubmissionIdByBusinessIdAsync(string businessId, CancellationToken cancellationToken = default);
    Task<UtilityResponse<List<string>>> GetSubmissionIdByRecordIdAsync(string recordId, CancellationToken cancellationToken = default);
    Task<UtilityResponse<List<string>>> GetRecordIdsAsync(CancellationToken cancellationToken = default);
    Task<UtilityResponse<List<string>>> GetRecordIdBySubmissionIdAsync(string submissionId, CancellationToken cancellationToken = default);
    Task<UtilityResponse<object>> GetRecordDetailBySubmissionIdAsync(string submissionId, CancellationToken cancellationToken = default);
    Task<UtilityResponse<List<string>>> GetAllBusinessIdAsync(CancellationToken cancellationToken = default);
    Task<UtilityResponse<List<string>>> GetBusinessIdBySubmissionIdAsync(string submissionId, CancellationToken cancellationToken = default);
}
