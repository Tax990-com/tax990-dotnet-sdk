using System.Text.Json.Serialization;

namespace Tax990.SDK.Models;

public class USAddress
{
    [JsonPropertyName("Address1")]
    public string? Address1 { get; set; }

    [JsonPropertyName("Address2")]
    public string? Address2 { get; set; }

    [JsonPropertyName("City")]
    public string? City { get; set; }

    [JsonPropertyName("State")]
    public string? State { get; set; }

    [JsonPropertyName("ZipCd")]
    public string? ZipCd { get; set; }
}

public class ForeignAddress
{
    [JsonPropertyName("Address1")]
    public string? Address1 { get; set; }

    [JsonPropertyName("Address2")]
    public string? Address2 { get; set; }

    [JsonPropertyName("City")]
    public string? City { get; set; }

    [JsonPropertyName("ProvinceOrStateNm")]
    public string? ProvinceOrStateNm { get; set; }

    [JsonPropertyName("Country")]
    public string? Country { get; set; }

    [JsonPropertyName("PostalCd")]
    public string? PostalCd { get; set; }
}
