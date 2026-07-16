using Microsoft.Extensions.DependencyInjection;
using Tax990.SDK.Authentication;
using Tax990.SDK.Clients;
using Tax990.SDK.Configuration;
using Tax990.SDK.Helpers;
using Tax990.SDK.Interfaces;

namespace Tax990.SDK.Extensions;

/// <summary>
/// Extension methods for registering the Tax990 SDK with dependency injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Tax990 SDK services with the dependency injection container.
    /// </summary>
    public static IServiceCollection AddTax990Sdk(this IServiceCollection services, Action<Tax990Configuration> configure)
    {
        var config = new Tax990Configuration();
        configure(config);
        config.Validate();
        var (apiUrl, oauthUrl) = config.ResolveUrls();

        services.AddSingleton(config);

        services.AddTransient<CorrelationIdHandler>();
        services.AddTransient<AuthorizationHandler>();

        services.AddSingleton(sp =>
        {
            var oauthHttpClient = new HttpClient(new CorrelationIdHandler { InnerHandler = new HttpClientHandler() })
            {
                BaseAddress = new Uri(oauthUrl),
                Timeout = TimeSpan.FromMilliseconds(config.TimeoutMs)
            };
            oauthHttpClient.DefaultRequestHeaders.Add("User-Agent", "Tax990-SDK-DotNet/0.1.0");
            return new OAuthClient(oauthHttpClient, config);
        });

        services.AddSingleton(sp => new TokenManager(sp.GetRequiredService<OAuthClient>()));

        services.AddHttpClient("Tax990Api", client =>
        {
            client.BaseAddress = new Uri(apiUrl);
            client.Timeout = TimeSpan.FromMilliseconds(config.TimeoutMs);
            client.DefaultRequestHeaders.Add("User-Agent", "Tax990-SDK-DotNet/0.1.0");
        })
        .AddHttpMessageHandler(sp => new AuthorizationHandler(sp.GetRequiredService<TokenManager>()))
        .AddHttpMessageHandler<CorrelationIdHandler>();

        services.AddSingleton<ITax990Client>(sp =>
        {
            var factory = sp.GetRequiredService<IHttpClientFactory>();
            var httpClient = factory.CreateClient("Tax990Api");
            return new Tax990Client(httpClient);
        });

        services.AddSingleton<IForm990NClient>(sp => sp.GetRequiredService<ITax990Client>().Form990N);
        services.AddSingleton<IOrganizationClient>(sp => sp.GetRequiredService<ITax990Client>().Organizations);
        services.AddSingleton<IFilingStatusClient>(sp => sp.GetRequiredService<ITax990Client>().FilingStatus);

        return services;
    }
}
