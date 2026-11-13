using System.Security.Cryptography;
using System.Text;

namespace Diten.InventoryService.Application.Features.Barcode.Services;

/// <summary>
/// Device keys and pairing codes (pack §8.2): 32 random bytes as base64url; the server keeps ONLY the SHA-256 hash (hex). The value itself is
/// returned once, in the answer that created it, and is never stored, logged or traced.
/// </summary>
public static class BarcodeSecrets
{
    /// <summary>A new 32-byte secret, base64url without padding (43 characters).</summary>
    public static string New()
        => Convert.ToBase64String(RandomNumberGenerator.GetBytes(BarcodeContract.SecretBytes)).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    /// <summary>The stored form of a secret: SHA-256, upper-case hex.</summary>
    public static string Hash(string secret) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));

    /// <summary>Does <paramref name="presented"/> hash to <paramref name="storedHash"/> (constant-time comparison)? A null stored hash matches nothing.</summary>
    public static bool Matches(string? storedHash, string? presented)
    {
        if (string.IsNullOrEmpty(storedHash) || string.IsNullOrEmpty(presented)) return false;
        return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(storedHash), Encoding.ASCII.GetBytes(Hash(presented)));
    }

    /// <summary>Is the value shaped like a secret of ours (43 base64url characters)?</summary>
    public static bool IsShaped(string? value)
        => value is { Length: BarcodeContract.SecretLength } && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
}
