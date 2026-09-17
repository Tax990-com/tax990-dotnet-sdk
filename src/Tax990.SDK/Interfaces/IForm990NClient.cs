using Tax990.SDK.Requests;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Interfaces;

public interface IForm990NClient
{
    Task<ApiResponse<SuccessRecord, ErrorRecord>> CreateAsync(CreateForm990NRequest request, string? idempotencyKey = null, CancellationToken cancellationToken = default);
    Task<ApiResponse<SuccessRecord, ErrorRecord>> UpdateAsync(UpdateForm990NRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<GetSuccessRecord, ErrorRecord>> GetAsync(GetForm990NParams parameters, CancellationToken cancellationToken = default);
    Task<ApiResponse<GetSuccessRecord, ErrorRecord>> ListAsync(ListForm990NParams parameters, CancellationToken cancellationToken = default);
    Task<ApiResponse<SuccessRecord, ErrorRecord>> DeleteAsync(DeleteForm990NParams parameters, CancellationToken cancellationToken = default);
    Task<ApiResponse<ValidateSuccessRecord, ValidateErrorRecord>> ValidateAsync(ValidateForm990NParams parameters, CancellationToken cancellationToken = default);
    Task<ApiResponse<TransmitSuccessRecord, TransmitErrorRecord>> TransmitAsync(TransmitForm990NRequest request, CancellationToken cancellationToken = default);
    Task<PDFResponse> GetPDFAsync(GetPDFParams parameters, CancellationToken cancellationToken = default);
    Task<ApiResponse<SuccessRecord, ErrorRecord>> StatusAsync(StatusParams parameters, CancellationToken cancellationToken = default);
}
