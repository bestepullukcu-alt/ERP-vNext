namespace Diten.InventoryService.Domain.Barcode.Rules;

/// <summary>
/// MOD-0182 supervisor PIN rules (pack §4.3, §8.5, §12; Q-4 = A) — pure. A PIN is 4..8 digits; one digit repeated (1111) and a run of
/// consecutive digits up or down (1234, 4321) are refused. Hashing is PBKDF2-SHA256 with at least <see cref="MinIterations"/> rounds.
/// </summary>
public static class SupervisorPinRules
{
    public const int MinLength = 4;
    public const int MaxLength = 8;

    /// <summary>The floor of the PBKDF2 rounds (pack §4.3, AC-19).</summary>
    public const int MinIterations = 100_000;

    /// <summary>The rounds a new PIN is hashed with.</summary>
    public const int Iterations = 210_000;

    public const int SaltBytes = 16;
    public const int HashBytes = 32;

    public static bool IsWellFormed(string? pin) => pin is { Length: >= MinLength and <= MaxLength } && pin.All(c => c is >= '0' and <= '9');

    /// <summary>The same digit throughout, or every digit one above (or one below) the previous.</summary>
    public static bool IsWeak(string pin)
    {
        if (pin.Length < 2) return true;
        var same = true;
        var up = true;
        var down = true;
        for (var i = 1; i < pin.Length; i++)
        {
            var step = pin[i] - pin[i - 1];
            same &= step == 0;
            up &= step == 1;
            down &= step == -1;
        }

        return same || up || down;
    }

    public static bool IsAcceptable(string? pin) => IsWellFormed(pin) && !IsWeak(pin!);

    /// <summary>A PIN record is usable while it has not expired (pack §8.5: none / expired → BARCODE_PIN_NOT_SET).</summary>
    public static bool IsValidAt(DateTimeOffset expiresAt, DateTimeOffset now) => expiresAt > now;

    public static bool IsLockedAt(DateTimeOffset? lockedUntil, DateTimeOffset now) => lockedUntil is { } until && until > now;
}
