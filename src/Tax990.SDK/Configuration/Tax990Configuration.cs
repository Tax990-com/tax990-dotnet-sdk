using Tax990.SDK.Constants;

namespace Tax990.SDK.Configuration;

/// <summary>
/// Configuration for the Tax990 SDK.
/// </summary>
public class Tax990Configuration
{
    /// <summary>
    /// Client ID issued by Tax990.
    /// </summary>
    public string ClientId { get; set; } = string.Empty;

    /// <summary>
    /// Client secret issued by Tax990.
    /// </summary>
    public string ClientSecret { get; set; } = string.Empty;

    /// <summary>
    /// User token issued by Tax990.
    /// </summary>
    public string UserToken { get; set; } = string.Empty;

    /// <summary>
    /// Target environment. Defaults to "sandbox".
    /// </summary>
    public string Environment { get; set; } = Environments.Sandbox;

    /// <summary>
    /// Override the default API base URL for the selected environment.
    /// </summary>
    public string? ApiUrl { get; set; }

    /// <summary>
    /// Override the default OAuth base URL for the selected environment.
    /// </summary>
    public string? OAuthUrl { get; set; }

    /// <summary>
    /// HTTP request timeout in milliseconds. Defaults to 30000.
    /// </summary>
    public int TimeoutMs { get; set; } = 30000;

    internal (string ApiUrl, string OAuthUrl) ResolveUrls()
    {
        if (!EnvironmentUrls.Urls.TryGetValue(Environment, out var urls))
        {
            throw new ArgumentException($"Unknown environment: {Environment}. Use '{Environments.Production}' or '{Environments.Sandbox}'.");
        }

        return (ApiUrl ?? urls.ApiUrl, OAuthUrl ?? urls.OAuthUrl);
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
