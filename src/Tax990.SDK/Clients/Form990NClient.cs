using Tax990.SDK.Helpers;
using Tax990.SDK.Interfaces;
using Tax990.SDK.Requests;
using Tax990.SDK.Responses;

namespace Tax990.SDK.Clients;

internal class Form990NClient : IForm990NClient
{
    private const string BasePath = "/v1/form990n";
    private readonly Tax990HttpClient _http;

    internal Form990NClient(Tax990HttpClient http)
    {
        _http = http;
    }

    public Task<ApiResponse<SuccessRecord, ErrorRecord>> CreateAsync(CreateForm990NRequest request, string? idempotencyKey = null, CancellationToken cancellationToken = default)
    {
        var headers = new Dictionary<string, string>
        {
            ["idempotency-key"] = idempotencyKey ?? Guid.NewGuid().ToString()
        };
        return _http.PostAsync<ApiResponse<SuccessRecord, ErrorRecord>>($"{BasePath}/create", request, headers, cancellationToken);
    }

    public Task<ApiResponse<SuccessRecord, ErrorRecord>> UpdateAsync(UpdateForm990NRequest request, CancellationToken cancellationToken = default)
    {
        return _http.PostAsync<ApiResponse<SuccessRecord, ErrorRecord>>($"{BasePath}/update", request, cancellationToken: cancellationToken);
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

    public Task<ApiResponse<GetSuccessRecord, ErrorRecord>> ListAsync(ListForm990NParams parameters, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["SubmissionId"] = parameters.SubmissionId,
            ["BusinessId"] = parameters.BusinessId
        };
        return _http.GetAsync<ApiResponse<GetSuccessRecord, ErrorRecord>>($"{BasePath}/list", queryParams, cancellationToken: cancellationToken);
    }

    public Task<ApiResponse<SuccessRecord, ErrorRecord>> DeleteAsync(DeleteForm990NParams parameters, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["SubmissionId"] = parameters.SubmissionId,
            ["RecordId"] = parameters.RecordId
        };
        return _http.DeleteAsync<ApiResponse<SuccessRecord, ErrorRecord>>($"{BasePath}/delete", queryParams, cancellationToken: cancellationToken);
    }

    public Task<ApiResponse<ValidateSuccessRecord, ValidateErrorRecord>> ValidateAsync(ValidateForm990NParams parameters, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["SubmissionId"] = parameters.SubmissionId,
            ["RecordIds"] = string.Join(",", parameters.RecordIds)
        };
        return _http.GetAsync<ApiResponse<ValidateSuccessRecord, ValidateErrorRecord>>($"{BasePath}/validate", queryParams, cancellationToken: cancellationToken);
    }

    public Task<ApiResponse<TransmitSuccessRecord, TransmitErrorRecord>> TransmitAsync(TransmitForm990NRequest request, CancellationToken cancellationToken = default)
    {
        return _http.PostAsync<ApiResponse<TransmitSuccessRecord, TransmitErrorRecord>>($"{BasePath}/transmit", request, cancellationToken: cancellationToken);
    }

    public Task<PDFResponse> GetPDFAsync(GetPDFParams parameters, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["SubmissionId"] = parameters.SubmissionId,
            ["RecordIds"] = parameters.RecordIds != null ? string.Join(",", parameters.RecordIds) : null
        };
        return _http.GetAsync<PDFResponse>($"{BasePath}/getPDF", queryParams, cancellationToken: cancellationToken);
    }

    public Task<ApiResponse<SuccessRecord, ErrorRecord>> StatusAsync(StatusParams parameters, CancellationToken cancellationToken = default)
    {
        var queryParams = new Dictionary<string, string?>
        {
            ["SubmissionId"] = parameters.SubmissionId,
            ["RecordIds"] = parameters.RecordIds != null ? string.Join(",", parameters.RecordIds) : null
        };
        return _http.GetAsync<ApiResponse<SuccessRecord, ErrorRecord>>($"{BasePath}/status", queryParams, cancellationToken: cancellationToken);
    }
}
