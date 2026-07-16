using System.Text.Json.Serialization;

namespace Tax990.SDK.Models;

internal class GenerateJWSRequest
{
    [JsonPropertyName("ClientId")]
    public string ClientId { get; set; } = string.Empty;

    [JsonPropertyName("ClientSecretId")]
    public string ClientSecretId { get; set; } = string.Empty;

    [JsonPropertyName("UserToken")]
    public string UserToken { get; set; } = string.Empty;
}

internal class GenerateJWSResponse
{
    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("response")]
    public GenerateJWSResponseData? Response { get; set; }
}

internal class GenerateJWSResponseData
{
    [JsonPropertyName("JWSToken")]
    public string? JWSToken { get; set; }
}

internal class Tax990TokenResponse
{
    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("message")]
    public string? Message { get; set; }

    [JsonPropertyName("response")]
    public Tax990TokenResponseData? Response { get; set; }
}

internal class Tax990TokenResponseData
{
    [JsonPropertyName("AccessToken")]
    public string? AccessToken { get; set; }

    [JsonPropertyName("TokenType")]
    public string? TokenType { get; set; }

    [JsonPropertyName("ExpiresIn")]
    public int? ExpiresIn { get; set; }

    [JsonPropertyName("Errors")]
    public TokenErrorData? Errors { get; set; }
}

internal class TokenErrorData
{
    [JsonPropertyName("ErrorCode")]
    public string? ErrorCode { get; set; }

    [JsonPropertyName("ErrorName")]
    public string? ErrorName { get; set; }

    [JsonPropertyName("ErrorMessage")]
    public string? ErrorMessage { get; set; }
}
