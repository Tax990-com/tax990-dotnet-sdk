using System.Text.Json.Serialization;

namespace Tax990.SDK.Models;

/// <summary>
/// Principal officer information.
/// </summary>
public class PrincipalOfficer
{
    [JsonPropertyName("OfficerNm")]
    public string? OfficerNm { get; set; }

    [JsonPropertyName("IsForeign")]
    public bool? IsForeign { get; set; }

    [JsonPropertyName("USAddress")]
    public USAddress? USAddress { get; set; }

    [JsonPropertyName("ForeignAddress")]
    public ForeignAddress? ForeignAddress { get; set; }
}

/// <summary>
/// Form 990-N filing data.
/// </summary>
public class Form990NData
{
    [JsonPropertyName("SequenceId")]
    public string? SequenceId { get; set; }

    [JsonPropertyName("RecordId")]
    public string? RecordId { get; set; }

    [JsonPropertyName("TaxYr")]
    public string? TaxYr { get; set; }

    [JsonPropertyName("TaxPeriodBeginDt")]
    public string? TaxPeriodBeginDt { get; set; }

    [JsonPropertyName("TaxPeriodEndDt")]
    public string? TaxPeriodEndDt { get; set; }

    [JsonPropertyName("IsGrossReceiptsUnder50K")]
    public bool? IsGrossReceiptsUnder50K { get; set; }

    [JsonPropertyName("IsOrganizationTerminated")]
    public bool? IsOrganizationTerminated { get; set; }

    [JsonPropertyName("WebsiteAddress")]
    public string? WebsiteAddress { get; set; }

    [JsonPropertyName("PrincipalOfficer")]
    public PrincipalOfficer? PrincipalOfficer { get; set; }
}

/// <summary>
/// A complete 990-N record containing business and form data.
/// </summary>
public class Form990NRecord
{
    [JsonPropertyName("Business")]
    public Business Business { get; set; } = new();

    [JsonPropertyName("Form990N")]
    public Form990NData Form990N { get; set; } = new();
}
