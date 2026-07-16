using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using Tax990.SDK.Authentication;
using Tax990.SDK.Configuration;

namespace Tax990.SDK.Tests.Authentication;

public class OAuthClientTests
{
    [Fact]
    public void SignJWSLocally_ReturnsValidJWT()
    {
        var config = new Tax990Configuration
        {
            ClientId = "test-client-id",
            ClientSecret = "test-client-secret-that-is-long-enough-for-hmac",
            UserToken = "test-user-token"
        };

        var httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:4000") };
        var oauthClient = new OAuthClient(httpClient, config);

        var jws = oauthClient.SignJWSLocally();

        Assert.False(string.IsNullOrWhiteSpace(jws));

        var handler = new JwtSecurityTokenHandler();
        var validationParams = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "test-client-id",
            ValidateAudience = true,
            ValidAudience = "test-user-token",
            ValidateLifetime = false,
            IssuerSigningKey = new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes("test-client-secret-that-is-long-enough-for-hmac"))
        };

        handler.ValidateToken(jws, validationParams, out var validatedToken);
        Assert.NotNull(validatedToken);
    }
}
