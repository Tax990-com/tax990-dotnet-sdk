using System.Security.Cryptography;
using System.Text;
using Tax990.SDK.Helpers;

namespace Tax990.SDK.Tests.Helpers;

public class WebhookVerifierTests
{
    private const string Secret = "test-webhook-secret";
    private const string Payload = "{\"event\":\"form990n.status_changed\"}";

    private static string ComputeSignature(string secret, string payload)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    [Fact]
    public void Verify_ValidSignature_ReturnsTrue()
    {
        var sig = ComputeSignature(Secret, Payload);
        Assert.True(WebhookVerifier.Verify(Secret, Payload, sig));
    }

    [Fact]
    public void Verify_InvalidSignature_ReturnsFalse()
    {
        Assert.False(WebhookVerifier.Verify(Secret, Payload, "0000000000000000000000000000000000000000000000000000000000000000"));
    }

    [Fact]
    public void Verify_TamperedPayload_ReturnsFalse()
    {
        var sig = ComputeSignature(Secret, Payload);
        Assert.False(WebhookVerifier.Verify(Secret, Payload + "tampered", sig));
    }

    [Fact]
    public void Verify_WrongSecret_ReturnsFalse()
    {
        var sig = ComputeSignature(Secret, Payload);
        Assert.False(WebhookVerifier.Verify("wrong-secret", Payload, sig));
    }
}
