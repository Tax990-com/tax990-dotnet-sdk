using Tax990.SDK.Requests;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Interfaces;

/// <summary>
/// Client for Form 990-N filing operations.
/// </summary>
public interface IForm990NClient
{
    /// <summary>
    /// Create new 990-N returns.
    /// </summary>
    Task<ApiResponse<SuccessRecord, ErrorRecord>> CreateAsync(CreateForm990NRequest request, string? idempotencyKey = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update existing 990-N returns.
    /// </summary>
    Task<ApiResponse<SuccessRecord, ErrorRecord>> UpdateAsync(UpdateForm990NRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieve a specific 990-N return.
    /// </summary>
    Task<ApiResponse<GetSuccessRecord, ErrorRecord>> GetAsync(GetForm990NParams parameters, CancellationToken cancellationToken = default);

    /// <summary>
    /// List 990-N returns by submission or business ID.
    /// </summary>
    Task<ApiResponse<GetSuccessRecord, ErrorRecord>> ListAsync(ListForm990NParams parameters, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete 990-N returns.
    /// </summary>
    Task<ApiResponse<SuccessRecord, ErrorRecord>> DeleteAsync(DeleteForm990NParams parameters, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validate 990-N returns against IRS rules.
    /// </summary>
    Task<ApiResponse<ValidateSuccessRecord, ValidateErrorRecord>> ValidateAsync(ValidateForm990NParams parameters, CancellationToken cancellationToken = default);

    /// <summary>
    /// Transmit 990-N returns to the IRS.
    /// </summary>
    Task<ApiResponse<TransmitSuccessRecord, TransmitErrorRecord>> TransmitAsync(TransmitForm990NRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get PDF URLs for 990-N returns.
    /// </summary>
    Task<PDFResponse> GetPDFAsync(GetPDFParams parameters, CancellationToken cancellationToken = default);

    /// <summary>
    /// Check IRS filing status for 990-N returns.
    /// </summary>
    Task<ApiResponse<SuccessRecord, ErrorRecord>> StatusAsync(StatusParams parameters, CancellationToken cancellationToken = default);
}
