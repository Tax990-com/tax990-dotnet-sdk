using System.Security.Cryptography;
using System.Text;

namespace Tax990.SDK.Helpers;

/// <summary>
/// Utility for verifying webhook HMAC-SHA256 signatures.
/// </summary>
public static class WebhookVerifier
{
    /// <summary>
    /// Verifies that a webhook payload matches the provided HMAC-SHA256 signature.
    /// </summary>
    /// <param name="secret">The shared HMAC secret.</param>
    /// <param name="payload">The raw request body.</param>
    /// <param name="signature">The hex-encoded signature from the webhook header.</param>
    /// <returns>True if the signature is valid.</returns>
    public static bool Verify(string secret, string payload, string signature)
    {
        if (string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(payload) || string.IsNullOrEmpty(signature))
            return false;

        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var payloadBytes = Encoding.UTF8.GetBytes(payload);

        using var hmac = new HMACSHA256(keyBytes);
        var computedHash = hmac.ComputeHash(payloadBytes);
        var computedHex = Convert.ToHexString(computedHash).ToLowerInvariant();

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(computedHex),
            Encoding.UTF8.GetBytes(signature));
    }
}
