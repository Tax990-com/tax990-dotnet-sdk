using System.Security.Cryptography;
using System.Text;
using Tax990.SDK.Helpers;

namespace Tax990.SDK.Tests.Helpers;

public class WebhookVerifierTests
{
    [Fact]
    public void Verify_ValidSignature_ReturnsTrue()
    {
        var secret = "test-secret";
        var payload = "{\"event\":\"test\"}";
        var signature = ComputeHmac(secret, payload);

        Assert.True(WebhookVerifier.Verify(secret, payload, signature));
    }

    [Fact]
    public void Verify_InvalidSignature_ReturnsFalse()
    {
        Assert.False(WebhookVerifier.Verify("secret", "payload", "invalidsignature"));
    }

    [Fact]
    public void Verify_EmptyInputs_ReturnsFalse()
    {
        Assert.False(WebhookVerifier.Verify("", "payload", "sig"));
        Assert.False(WebhookVerifier.Verify("secret", "", "sig"));
        Assert.False(WebhookVerifier.Verify("secret", "payload", ""));
    }

    private static string ComputeHmac(string secret, string payload)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}
