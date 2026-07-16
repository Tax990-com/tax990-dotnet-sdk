using Tax990.SDK.Authentication;
using Tax990.SDK.Configuration;
using Tax990.SDK.Helpers;
using Tax990.SDK.Interfaces;

namespace Tax990.SDK.Clients;

/// <summary>
/// Main client for the Tax990 Public API.
/// </summary>
public class Tax990Client : ITax990Client, IDisposable
{
    private readonly HttpClient _oauthHttpClient;
    private readonly HttpClient _apiHttpClient;
    private bool _disposed;

    /// <inheritdoc />
    public IForm990NClient Form990N { get; }

    /// <inheritdoc />
    public IOrganizationClient Organizations { get; }

    /// <inheritdoc />
    public IFilingStatusClient FilingStatus { get; }

    /// <summary>
    /// Create a new Tax990Client with the provided configuration.
    /// </summary>
    public Tax990Client(Tax990Configuration config)
    {
        config.Validate();
        var (apiUrl, oauthUrl) = config.ResolveUrls();

        _oauthHttpClient = new HttpClient(new CorrelationIdHandler { InnerHandler = new HttpClientHandler() })
        {
            BaseAddress = new Uri(oauthUrl),
            Timeout = TimeSpan.FromMilliseconds(config.TimeoutMs)
        };
        _oauthHttpClient.DefaultRequestHeaders.Add("User-Agent", "Tax990-SDK-DotNet/0.1.0");

        var oauthClient = new OAuthClient(_oauthHttpClient, config);
        var tokenManager = new TokenManager(oauthClient);

        var authHandler = new AuthorizationHandler(tokenManager)
        {
            InnerHandler = new CorrelationIdHandler
            {
                InnerHandler = new HttpClientHandler()
            }
        };

        _apiHttpClient = new HttpClient(authHandler)
        {
            BaseAddress = new Uri(apiUrl),
            Timeout = TimeSpan.FromMilliseconds(config.TimeoutMs)
        };
        _apiHttpClient.DefaultRequestHeaders.Add("User-Agent", "Tax990-SDK-DotNet/0.1.0");

        var httpClient = new Tax990HttpClient(_apiHttpClient);
        Form990N = new Form990NClient(httpClient);
        Organizations = new OrganizationClient(httpClient);
        FilingStatus = new FilingStatusClient(httpClient);
    }

    /// <summary>
    /// Create a Tax990Client using pre-configured HttpClient instances (for DI scenarios).
    /// </summary>
    internal Tax990Client(HttpClient apiHttpClient)
    {
        _oauthHttpClient = null!;
        _apiHttpClient = apiHttpClient;

        var httpClient = new Tax990HttpClient(apiHttpClient);
        Form990N = new Form990NClient(httpClient);
        Organizations = new OrganizationClient(httpClient);
        FilingStatus = new FilingStatusClient(httpClient);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _oauthHttpClient?.Dispose();
        _apiHttpClient?.Dispose();
        GC.SuppressFinalize(this);
    }
}
