using System.Security.Cryptography;
using System.Text;

namespace Tax990.SDK.Helpers;

public static class WebhookVerifier
{
    public static bool Verify(string secret, string payload, string signature)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var payloadBytes = Encoding.UTF8.GetBytes(payload);

        using var hmac = new HMACSHA256(keyBytes);
        var computed = hmac.ComputeHash(payloadBytes);
        var computedHex = Convert.ToHexString(computed).ToLowerInvariant();

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(computedHex),
            Encoding.UTF8.GetBytes(signature.ToLowerInvariant()));
    }
}
