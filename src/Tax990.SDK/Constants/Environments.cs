namespace Tax990.SDK.Constants;

/// <summary>
/// Available API environments.
/// </summary>
public static class Environments
{
    public const string Production = "production";
    public const string Sandbox = "sandbox";
}

/// <summary>
/// Default URLs for each environment.
/// </summary>
internal static class EnvironmentUrls
{
    internal static readonly Dictionary<string, (string ApiUrl, string OAuthUrl)> Urls = new(StringComparer.OrdinalIgnoreCase)
    {
        [Environments.Production] = ("https://api.tax990.com", "https://oauth.tax990.com"),
        [Environments.Sandbox] = ("http://localhost:9005", "http://localhost:4000")
    };
}
