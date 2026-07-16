using System.Net.Http.Headers;
using Tax990.SDK.Authentication;

namespace Tax990.SDK.Helpers;

/// <summary>
/// Delegating handler that attaches a Bearer token to every outgoing request.
/// </summary>
internal class AuthorizationHandler : DelegatingHandler
{
    private readonly TokenManager _tokenManager;

    internal AuthorizationHandler(TokenManager tokenManager)
    {
        _tokenManager = tokenManager;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _tokenManager.GetTokenAsync(cancellationToken).ConfigureAwait(false);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
