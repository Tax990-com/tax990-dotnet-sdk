using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Tax990.SDK.Configuration;
using Tax990.SDK.Exceptions;
using Tax990.SDK.Models;
using Tax990.SDK.Serialization;

namespace Tax990.SDK.Authentication;

internal class OAuthClient
{
    private readonly HttpClient _httpClient;
    private readonly Tax990Configuration _config;

    internal OAuthClient(HttpClient httpClient, Tax990Configuration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    internal string SignJWSLocally()
    {
        var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_config.ClientSecret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var handler = new JsonWebTokenHandler();
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _config.ClientId,
            Subject = new System.Security.Claims.ClaimsIdentity(new[]
            {
                new System.Security.Claims.Claim("sub", _config.ClientId)
            }),
            Audience = _config.UserToken,
            IssuedAt = DateTime.UtcNow,
            SigningCredentials = credentials
        };

        return handler.CreateToken(descriptor);
    }

    internal async Task<(string AccessToken, int ExpiresIn)> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        var jws = SignJWSLocally();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/Auth/GetTax990Token");
        request.Headers.TryAddWithoutValidation("authentication", jws);

        var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var content = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        Tax990TokenResponse? tokenResponse;
        try
        {
            tokenResponse = JsonSerializer.Deserialize<Tax990TokenResponse>(content, JsonOptions.Default);
        }
        catch (JsonException ex)
        {
            throw new AuthenticationException($"Failed to parse token response: {content}", innerException: ex);
        }

        if (tokenResponse?.Response?.Errors != null)
        {
            throw new AuthenticationException(
                tokenResponse.Response.Errors.ErrorMessage ?? "Authentication failed.");
        }

        if (string.IsNullOrEmpty(tokenResponse?.Response?.AccessToken))
        {
            throw new AuthenticationException("No access token in response.");
        }

        return (tokenResponse.Response.AccessToken, tokenResponse.Response.ExpiresIn ?? 3600);
    }
}
