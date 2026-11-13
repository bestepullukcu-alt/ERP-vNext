using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;

namespace Diten.Platform.Infrastructure.Services.TenantSecrets;

/// <summary>
/// MOD-0012-FU01 §8.2 (F-5) — the vault's own start-up validation of the KEK (<c>ValidateOnStart</c>). MOD-0012's
/// <c>SecretRequirementValidator</c> counts characters and compares previous ≠ current only for the JWT collection, and
/// Building.Blocks is a protected path, so the rules live here:
/// <list type="bullet">
/// <item><c>CurrentId</c>: 1..32 of <c>[a-z0-9-]</c>;</item>
/// <item><c>Current</c>: valid base64, exactly 32 bytes decoded, not a known placeholder, not 32 zero bytes;</item>
/// <item>every <c>Previous</c>: the same rules; ids distinct and different from <c>CurrentId</c>; decoded bytes different
/// from <c>Current</c>.</item>
/// </list>
/// No KEK at all is accepted only while no vault consumer is configured. A failure names the KEY and the RULE — never a value.
/// </summary>
public sealed partial class TenantSecretVaultOptionsValidator : IValidateOptions<TenantSecretVaultOptions>
{
    private const int KeyBytes = 32;

    /// <summary>The MOD-0012 placeholder list (<c>SecretRequirementValidator.WeakPlaceholders</c>), compared case-insensitively.</summary>
    private static readonly string[] KnownPlaceholders =
    [
        "change-me",
        "change-me-in-production",
        "default-secret",
        "local-dev-secret",
        "password",
        "test",
        "admin",
        "123456"
    ];

    public ValidateOptionsResult Validate(string? name, TenantSecretVaultOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var previous = options.Previous ?? [];
        var hasCurrentId = !string.IsNullOrEmpty(options.CurrentId);
        var hasCurrent = !string.IsNullOrEmpty(options.Current);

        if (!hasCurrentId && !hasCurrent && previous.Count == 0)
        {
            return options.ConsumersConfigured
                ? Fail(TenantSecretVaultOptions.CurrentKey, "is required when a tenant secret vault consumer is configured")
                : ValidateOptionsResult.Success;
        }

        if (!hasCurrentId || !KekIdPattern().IsMatch(options.CurrentId!))
        {
            return Fail(TenantSecretVaultOptions.CurrentIdKey, "must be 1..32 characters of [a-z0-9-]");
        }

        if (!hasCurrent)
        {
            return Fail(TenantSecretVaultOptions.CurrentKey, "is required (missing or empty)");
        }

        if (KeyRule(options.Current!, out var current) is { } currentRule)
        {
            return Fail(TenantSecretVaultOptions.CurrentKey, currentRule);
        }

        var ids = new HashSet<string>(StringComparer.Ordinal) { options.CurrentId! };
        try
        {
            foreach (var entry in previous)
            {
                var key = $"{TenantSecretVaultOptions.PreviousPrefix}:{(entry?.Id is { Length: > 0 and <= 32 } id && KekIdPattern().IsMatch(id) ? id : "{id}")}";
                if (entry?.Id is null || !KekIdPattern().IsMatch(entry.Id))
                {
                    return Fail(key, "the id must be 1..32 characters of [a-z0-9-]");
                }

                if (!ids.Add(entry.Id))
                {
                    return Fail(key, "the id must be unique and different from CurrentId");
                }

                if (string.IsNullOrEmpty(entry.Value))
                {
                    return Fail(key, "is required (missing or empty)");
                }

                if (KeyRule(entry.Value, out var bytes) is { } previousRule)
                {
                    return Fail(key, previousRule);
                }

                try
                {
                    if (CryptographicOperations.FixedTimeEquals(bytes, current))
                    {
                        return Fail(key, "must differ from the current key");
                    }
                }
                finally
                {
                    CryptographicOperations.ZeroMemory(bytes);
                }
            }
        }
        finally
        {
            CryptographicOperations.ZeroMemory(current);
        }

        return ValidateOptionsResult.Success;
    }

    /// <summary>The rule a key value breaks, or null; <paramref name="bytes"/> is the decoded key when it breaks none.</summary>
    internal static string? KeyRule(string value, out byte[] bytes)
    {
        bytes = [];
        var trimmed = value.Trim();
        if (KnownPlaceholders.Any(placeholder => string.Equals(trimmed, placeholder, StringComparison.OrdinalIgnoreCase)))
        {
            return "must not be a known placeholder";
        }

        var buffer = new byte[(value.Length * 3 / 4) + 3];
        if (!Convert.TryFromBase64String(value, buffer, out var written))
        {
            CryptographicOperations.ZeroMemory(buffer);
            return "must be valid base64";
        }

        if (written != KeyBytes)
        {
            CryptographicOperations.ZeroMemory(buffer);
            return "must decode to exactly 32 bytes";
        }

        var decoded = buffer.AsSpan(0, KeyBytes).ToArray();
        CryptographicOperations.ZeroMemory(buffer);
        if (decoded.All(b => b == 0))
        {
            return "must not be 32 zero bytes";
        }

        bytes = decoded;
        return null;
    }

    private static ValidateOptionsResult Fail(string key, string rule) =>
        ValidateOptionsResult.Fail($"Tenant secret vault key configuration is invalid: '{key}' {rule}.");

    [GeneratedRegex("^[a-z0-9-]{1,32}$")]
    private static partial Regex KekIdPattern();
}
