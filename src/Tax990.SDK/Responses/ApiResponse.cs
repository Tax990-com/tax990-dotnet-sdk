using System.Text.Json.Serialization;

namespace Tax990.SDK.Responses;

/// <summary>
/// Standard API response envelope.
/// </summary>
public class ApiResponse<TSuccess, TError>
{
    [JsonPropertyName("StatusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("StatusNm")]
    public string? StatusNm { get; set; }

    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; set; }

    [JsonPropertyName("CorrelationId")]
    public string? CorrelationId { get; set; }

    [JsonPropertyName("SubmissionId")]
    public string? SubmissionId { get; set; }

    [JsonPropertyName("Form990NRecords")]
    public Form990NRecordsEnvelope<TSuccess, TError>? Form990NRecords { get; set; }

    [JsonPropertyName("Errors")]
    public List<StructuredError>? Errors { get; set; }
}

/// <summary>
/// Container for success and error records.
/// </summary>
public class Form990NRecordsEnvelope<TSuccess, TError>
{
    [JsonPropertyName("SuccessRecords")]
    public List<TSuccess>? SuccessRecords { get; set; }

    [JsonPropertyName("ErrorRecords")]
    public List<TError>? ErrorRecords { get; set; }
}

/// <summary>
/// A structured error from the API.
/// </summary>
public class StructuredError
{
    [JsonPropertyName("Classification")]
    public string? Classification { get; set; }

    [JsonPropertyName("Code")]
    public string? Code { get; set; }

    [JsonPropertyName("Message")]
    public string? Message { get; set; }

    [JsonPropertyName("Field")]
    public string? Field { get; set; }
}
