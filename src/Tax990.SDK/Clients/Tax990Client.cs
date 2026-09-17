using Tax990.SDK.Authentication;
using Tax990.SDK.Configuration;
using Tax990.SDK.Helpers;
using Tax990.SDK.Interfaces;

namespace Tax990.SDK.Clients;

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

    /// <inheritdoc />
    public IUtilityClient Utility { get; }

    /// <inheritdoc />
    public INonprofitsClient Nonprofits { get; }

    public Tax990Client(Tax990Configuration config)
    {
        config.Validate();
        var (apiUrl, oauthUrl) = config.ResolveUrls();

        _oauthHttpClient = new HttpClient(new CorrelationIdHandler { InnerHandler = new HttpClientHandler() })
        {
            BaseAddress = new Uri(oauthUrl),
            Timeout = TimeSpan.FromMilliseconds(config.TimeoutMs)
        };
        _oauthHttpClient.DefaultRequestHeaders.Add("User-Agent", "Tax990-SDK-DotNet/2.0.0");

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
        _apiHttpClient.DefaultRequestHeaders.Add("User-Agent", "Tax990-SDK-DotNet/2.0.0");

        var httpClient = new Tax990HttpClient(_apiHttpClient);
        Form990N = new Form990NClient(httpClient);
        Organizations = new OrganizationClient(httpClient);
        FilingStatus = new FilingStatusClient(httpClient);
        Utility = new UtilityClient(httpClient);
        Nonprofits = new NonprofitsClient(httpClient);
    }

    internal Tax990Client(HttpClient apiHttpClient)
    {
        _oauthHttpClient = null!;
        _apiHttpClient = apiHttpClient;

        var httpClient = new Tax990HttpClient(apiHttpClient);
        Form990N = new Form990NClient(httpClient);
        Organizations = new OrganizationClient(httpClient);
        FilingStatus = new FilingStatusClient(httpClient);
        Utility = new UtilityClient(httpClient);
        Nonprofits = new NonprofitsClient(httpClient);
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
