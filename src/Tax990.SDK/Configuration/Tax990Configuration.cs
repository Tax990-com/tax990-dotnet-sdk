using Tax990.SDK.Constants;

namespace Tax990.SDK.Configuration;

public class Tax990Configuration
{
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string UserToken { get; set; } = string.Empty;
    public string Environment { get; set; } = Environments.Sandbox;
    public string? ApiUrl { get; set; }
    public string? OAuthUrl { get; set; }
    public int TimeoutMs { get; set; } = 30000;

    internal (string ApiUrl, string OAuthUrl) ResolveUrls()
    {
        var envApiUrl = System.Environment.GetEnvironmentVariable("TAX990_API_URL") ?? string.Empty;
        var envOAuthUrl = System.Environment.GetEnvironmentVariable("TAX990_OAUTH_URL") ?? string.Empty;
        return (ApiUrl ?? envApiUrl, OAuthUrl ?? envOAuthUrl);
    }

    internal void Validate()
    {
        if (string.IsNullOrWhiteSpace(ClientId))
            throw new ArgumentException("ClientId is required.", nameof(ClientId));
        if (string.IsNullOrWhiteSpace(ClientSecret))
            throw new ArgumentException("ClientSecret is required.", nameof(ClientSecret));
        if (string.IsNullOrWhiteSpace(UserToken))
            throw new ArgumentException("UserToken is required.", nameof(UserToken));
    }
}
