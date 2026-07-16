using System.Text.Json.Serialization;
using Tax990.SDK.Models;

namespace Tax990.SDK.Requests;

/// <summary>
/// Request body for creating new 990-N returns.
/// </summary>
public class CreateForm990NRequest
{
    [JsonPropertyName("Form990NRecords")]
    public List<Form990NRecord> Form990NRecords { get; set; } = new();
}

/// <summary>
/// Request body for updating existing 990-N returns.
/// </summary>
public class UpdateForm990NRequest
{
    [JsonPropertyName("SubmissionId")]
    public string SubmissionId { get; set; } = string.Empty;

    [JsonPropertyName("IsAllowPartialUpdates")]
    public bool IsAllowPartialUpdates { get; set; }

    [JsonPropertyName("Form990NRecords")]
    public List<Form990NRecord> Form990NRecords { get; set; } = new();
}

/// <summary>
/// Request body for transmitting 990-N returns to the IRS.
/// </summary>
public class TransmitForm990NRequest
{
    [JsonPropertyName("SubmissionId")]
    public string SubmissionId { get; set; } = string.Empty;

    [JsonPropertyName("RecordIds")]
    public List<string>? RecordIds { get; set; }
}

/// <summary>
/// Query parameters for retrieving a 990-N return.
/// </summary>
public class GetForm990NParams
{
    public string SubmissionId { get; set; } = string.Empty;
    public string? RecordId { get; set; }
}

/// <summary>
/// Query parameters for listing 990-N returns.
/// </summary>
public class ListForm990NParams
{
    public string? SubmissionId { get; set; }
    public string? BusinessId { get; set; }
}

/// <summary>
/// Query parameters for deleting 990-N returns.
/// </summary>
public class DeleteForm990NParams
{
    public string SubmissionId { get; set; } = string.Empty;
    public string? RecordId { get; set; }
}

/// <summary>
/// Query parameters for validating 990-N returns.
/// </summary>
public class ValidateForm990NParams
{
    public string SubmissionId { get; set; } = string.Empty;
    public List<string> RecordIds { get; set; } = new();
}

/// <summary>
/// Query parameters for retrieving PDF URLs.
/// </summary>
public class GetPDFParams
{
    public string SubmissionId { get; set; } = string.Empty;
    public List<string>? RecordIds { get; set; }
}

/// <summary>
/// Query parameters for checking filing status.
/// </summary>
public class StatusParams
{
    public string SubmissionId { get; set; } = string.Empty;
    public List<string>? RecordIds { get; set; }
}
