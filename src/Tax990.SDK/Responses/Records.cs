using System.Text.Json.Serialization;
using Tax990.SDK.Models;

namespace Tax990.SDK.Responses;

public class SuccessRecord
{
    [JsonPropertyName("SequenceId")]
    public string? SequenceId { get; set; }

    [JsonPropertyName("RecordId")]
    public string? RecordId { get; set; }

    [JsonPropertyName("BusinessId")]
    public string? BusinessId { get; set; }

    [JsonPropertyName("RecordStatus")]
    public string? RecordStatus { get; set; }

    [JsonPropertyName("CreatedTs")]
    public string? CreatedTs { get; set; }

    [JsonPropertyName("UpdatedTs")]
    public string? UpdatedTs { get; set; }

    [JsonPropertyName("ReturnNumber")]
    public string? ReturnNumber { get; set; }

    [JsonPropertyName("Message")]
    public string? Message { get; set; }
}

public class ErrorRecord
{
    [JsonPropertyName("SequenceId")]
    public string? SequenceId { get; set; }

    [JsonPropertyName("RecordId")]
    public string? RecordId { get; set; }

    [JsonPropertyName("BusinessId")]
    public string? BusinessId { get; set; }

    [JsonPropertyName("RecordStatus")]
    public string? RecordStatus { get; set; }

    [JsonPropertyName("Errors")]
    public List<StructuredError>? Errors { get; set; }
}

public class GetSuccessRecord : SuccessRecord
{
    [JsonPropertyName("Business")]
    public Business? Business { get; set; }

    [JsonPropertyName("Form990N")]
    public GetForm990NDetails? Form990N { get; set; }
}

public class GetForm990NDetails
{
    [JsonPropertyName("TaxYear")]
    public string? TaxYear { get; set; }

    [JsonPropertyName("TaxPeriodBeginDate")]
    public string? TaxPeriodBeginDate { get; set; }

    [JsonPropertyName("TaxPeriodEndDate")]
    public string? TaxPeriodEndDate { get; set; }

    [JsonPropertyName("IsGrossReceiptsUnder50K")]
    public bool? IsGrossReceiptsUnder50K { get; set; }

    [JsonPropertyName("IsOrganizationTerminated")]
    public bool? IsOrganizationTerminated { get; set; }

    [JsonPropertyName("WebsiteAddress")]
    public string? WebsiteAddress { get; set; }

    [JsonPropertyName("PrincipalOfficer")]
    public PrincipalOfficer? PrincipalOfficer { get; set; }
}

public class ValidateSuccessRecord
{
    [JsonPropertyName("SequenceId")]
    public string? SequenceId { get; set; }

    [JsonPropertyName("RecordId")]
    public string? RecordId { get; set; }

    [JsonPropertyName("Warnings")]
    public List<ValidationWarning>? Warnings { get; set; }
}

public class ValidateErrorRecord
{
    [JsonPropertyName("SequenceId")]
    public string? SequenceId { get; set; }

    [JsonPropertyName("RecordId")]
    public string? RecordId { get; set; }

    [JsonPropertyName("Errors")]
    public List<ValidationWarning>? Errors { get; set; }
}

public class ValidationWarning
{
    [JsonPropertyName("ErrorCode")]
    public string? ErrorCode { get; set; }

    [JsonPropertyName("Name")]
    public string? Name { get; set; }

    [JsonPropertyName("Message")]
    public string? Message { get; set; }
}

public class TransmitSuccessRecord
{
    [JsonPropertyName("SequenceId")]
    public string? SequenceId { get; set; }

    [JsonPropertyName("RecordId")]
    public string? RecordId { get; set; }

    [JsonPropertyName("Status")]
    public string? Status { get; set; }

    [JsonPropertyName("StatusTs")]
    public string? StatusTs { get; set; }
}

public class TransmitErrorRecord
{
    [JsonPropertyName("SequenceId")]
    public string? SequenceId { get; set; }

    [JsonPropertyName("RecordId")]
    public string? RecordId { get; set; }

    [JsonPropertyName("Status")]
    public string? Status { get; set; }

    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; set; }
}

public class PDFRecord
{
    [JsonPropertyName("RecordId")]
    public string? RecordId { get; set; }

    [JsonPropertyName("PDFUrl")]
    public string? PDFUrl { get; set; }
}

public class PDFErrorRecord
{
    [JsonPropertyName("RecordId")]
    public string? RecordId { get; set; }

    [JsonPropertyName("Message")]
    public string? Message { get; set; }
}

public class PDFResponse
{
    [JsonPropertyName("StatusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("StatusName")]
    public string? StatusName { get; set; }

    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; set; }

    [JsonPropertyName("CorrelationId")]
    public string? CorrelationId { get; set; }

    [JsonPropertyName("SubmissionId")]
    public string? SubmissionId { get; set; }

    [JsonPropertyName("Form990NRecords")]
    public List<PDFRecord>? Form990NRecords { get; set; }

    [JsonPropertyName("Errors")]
    public List<PDFErrorRecord>? Errors { get; set; }
}

public class UtilityResponse<T>
{
    [JsonPropertyName("StatusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; set; }

    [JsonPropertyName("Data")]
    public T? Data { get; set; }
}

public class PingResponse
{
    [JsonPropertyName("StatusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("Message")]
    public string? Message { get; set; }
}

public class NonprofitsResponse
{
    [JsonPropertyName("StatusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; set; }

    [JsonPropertyName("OrganizationDetail")]
    public OrganizationDetail? OrganizationDetail { get; set; }
}

public class OrganizationDetail
{
    [JsonPropertyName("EIN")]
    public string? EIN { get; set; }

    [JsonPropertyName("OrganizationNm")]
    public string? OrganizationNm { get; set; }

    [JsonPropertyName("City")]
    public string? City { get; set; }

    [JsonPropertyName("State")]
    public string? State { get; set; }

    [JsonPropertyName("Country")]
    public string? Country { get; set; }
}
