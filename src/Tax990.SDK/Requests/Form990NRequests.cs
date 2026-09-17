using System.Text.Json.Serialization;
using Tax990.SDK.Models;

namespace Tax990.SDK.Requests;

public class CreateForm990NRequest
{
    [JsonPropertyName("Form990NRecords")]
    public List<Form990NRecord> Form990NRecords { get; set; } = new();
}

public class UpdateForm990NRequest
{
    [JsonPropertyName("SubmissionId")]
    public string SubmissionId { get; set; } = string.Empty;

    [JsonPropertyName("IsAllowPartialUpdates")]
    public bool IsAllowPartialUpdates { get; set; }

    [JsonPropertyName("Form990NRecords")]
    public List<Form990NRecord> Form990NRecords { get; set; } = new();
}

public class TransmitForm990NRequest
{
    [JsonPropertyName("SubmissionId")]
    public string SubmissionId { get; set; } = string.Empty;

    [JsonPropertyName("RecordIds")]
    public List<string>? RecordIds { get; set; }
}

public class GetForm990NParams
{
    public string SubmissionId { get; set; } = string.Empty;
    public string? RecordId { get; set; }
}

public class ListForm990NParams
{
    public string? SubmissionId { get; set; }
    public string? BusinessId { get; set; }
}

public class DeleteForm990NParams
{
    public string SubmissionId { get; set; } = string.Empty;
    public string? RecordId { get; set; }
}

public class ValidateForm990NParams
{
    public string SubmissionId { get; set; } = string.Empty;
    public List<string> RecordIds { get; set; } = new();
}

public class GetPDFParams
{
    public string SubmissionId { get; set; } = string.Empty;
    public List<string>? RecordIds { get; set; }
}

public class StatusParams
{
    public string SubmissionId { get; set; } = string.Empty;
    public List<string>? RecordIds { get; set; }
}
