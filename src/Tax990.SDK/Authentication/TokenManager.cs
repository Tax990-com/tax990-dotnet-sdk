namespace Tax990.SDK.Authentication;

internal class TokenManager
{
    private static readonly TimeSpan ExpiryBuffer = TimeSpan.FromSeconds(30);

    private readonly OAuthClient _oauthClient;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private string? _accessToken;
    private DateTimeOffset _expiresAt;

    internal TokenManager(OAuthClient oauthClient)
    {
        _oauthClient = oauthClient;
    }

    internal async Task<string> GetTokenAsync(CancellationToken cancellationToken = default)
    {
        if (_accessToken != null && DateTimeOffset.UtcNow < _expiresAt - ExpiryBuffer)
        {
            return _accessToken;
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_accessToken != null && DateTimeOffset.UtcNow < _expiresAt - ExpiryBuffer)
            {
                return _accessToken;
            }

            var (accessToken, expiresIn) = await _oauthClient.GetAccessTokenAsync(cancellationToken).ConfigureAwait(false);
            _accessToken = accessToken;
            _expiresAt = DateTimeOffset.UtcNow.AddSeconds(expiresIn);
            return _accessToken;
        }
        finally
        {
            _lock.Release();
        }
    }

    internal void ClearToken()
    {
        _accessToken = null;
    }
}
