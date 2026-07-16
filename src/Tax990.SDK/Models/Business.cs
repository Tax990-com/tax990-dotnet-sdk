using System.Text.Json.Serialization;

namespace Tax990.SDK.Models;

/// <summary>
/// Organization/business details for a 990-N filing.
/// </summary>
public class Business
{
    [JsonPropertyName("BusinessId")]
    public string? BusinessId { get; set; }

    [JsonPropertyName("BusinessNm")]
    public string? BusinessNm { get; set; }

    [JsonPropertyName("EIN")]
    public string? EIN { get; set; }

    [JsonPropertyName("DBANm")]
    public string? DBANm { get; set; }

    [JsonPropertyName("InCareOfNm")]
    public string? InCareOfNm { get; set; }

    [JsonPropertyName("EmailAddress")]
    public string? EmailAddress { get; set; }

    [JsonPropertyName("Phone")]
    public string? Phone { get; set; }

    [JsonPropertyName("IsForeign")]
    public bool? IsForeign { get; set; }

    [JsonPropertyName("USAddress")]
    public USAddress? USAddress { get; set; }

    [JsonPropertyName("ForeignAddress")]
    public ForeignAddress? ForeignAddress { get; set; }
}
