using System.Security.Cryptography;
using System.Text;
using Diten.InventoryService.Domain.Barcode.Entities;
using Diten.InventoryService.Domain.Barcode.Rules;

namespace Diten.InventoryService.Application.Features.Barcode.Services;

/// <summary>A PIN's stored form: the PBKDF2 hash, its salt (both base64) and the iteration count.</summary>
public sealed record SupervisorPinHash(string Hash, string Salt, int Iterations);

/// <summary>
/// Supervisor PIN hashing (pack §4.3, AC-19): PBKDF2-SHA256 with a random salt and at least <see cref="SupervisorPinRules.MinIterations"/>
/// rounds (.NET <see cref="Rfc2898DeriveBytes.Pbkdf2(byte[], byte[], int, HashAlgorithmName, int)"/>). A 4..8 digit PIN is recoverable from
/// a plain hash in seconds — this is the only form a PIN is ever stored in, and it is stored only on the supervisor's own record.
/// </summary>
public static class SupervisorPinHasher
{
    public static SupervisorPinHash Hash(string pin)
    {
        var salt = RandomNumberGenerator.GetBytes(SupervisorPinRules.SaltBytes);
        return new SupervisorPinHash(Convert.ToBase64String(Derive(pin, salt, SupervisorPinRules.Iterations)), Convert.ToBase64String(salt),
            SupervisorPinRules.Iterations);
    }

    /// <summary>Does the PIN match the record (constant-time)? The record's own salt and iteration count are used.</summary>
    public static bool Verify(SupervisorPin record, string pin)
    {
        if (record.Iterations < 1 || string.IsNullOrEmpty(record.PinHash) || string.IsNullOrEmpty(record.Salt)) return false;
        var expected = Convert.FromBase64String(record.PinHash);
        return CryptographicOperations.FixedTimeEquals(expected, Derive(pin, Convert.FromBase64String(record.Salt), record.Iterations));
    }

    private static byte[] Derive(string pin, byte[] salt, int iterations)
        => Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(pin), salt, iterations, HashAlgorithmName.SHA256, SupervisorPinRules.HashBytes);
}
