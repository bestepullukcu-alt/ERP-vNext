using Diten.Platform.API.Configuration;
using Diten.Platform.Application.Features.TenantSecrets;
using Microsoft.Extensions.Options;

namespace Diten.Platform.API.Security;

/// <summary>
/// MOD-0012-FU01 §8.3 — start-up validation of the closed consumer list (<c>ValidateOnStart</c>; emsal
/// <c>TrustedDocumentRepositoryConsumerAuthorizationOptionsValidator</c>). Every configured entry must match the set FIXED
/// IN CODE below: a known module, that module's service name, legal-entity rule and delegated permission, a non-empty
/// subset of its allowed names, grace names from its grace set (and among the entry's own names), a non-empty client id.
/// A second entry for the same module or the same client id, or more than sixteen entries → the Platform does not start.
/// <para>Adding a consumer or a name (e.g. MOD-0179 v1.1's <c>SftpPassword</c>) is a pack revision + review + approval row +
/// this code set (+ an Auth client for a new consumer); writing configuration is never enough.</para>
/// </summary>
public sealed class TrustedSecretVaultConsumerAuthorizationOptionsValidator :
    IValidateOptions<TrustedSecretVaultConsumerAuthorizationOptions>
{
    public const string ConfigurationError = "SECRET_VAULT_CONSUMER_CONFIGURATION_INVALID";

    /// <summary>v1: one consumer — MOD-0179 (3PL Integration), the three API-channel names (MOD-0179 r3; Q-6 grace for the inbound signing secret).</summary>
    public static readonly IReadOnlyDictionary<string, AllowedConsumer> AllowedConsumers =
        new Dictionary<string, AllowedConsumer>(StringComparer.Ordinal)
        {
            ["MOD-0179"] = new AllowedConsumer(
                ServiceName: "Diten.Inventory",
                AllowedNames: new HashSet<string>(StringComparer.Ordinal) { "ApiKey", "OAuthClientSecret", "InboundSigningSecret" },
                LegalEntity: TenantSecretLegalEntityRule.Required,
                DelegatedPermission: "warehouse.third-party-logistics.channels.configure",
                VerificationGraceNames: new HashSet<string>(StringComparer.Ordinal) { "InboundSigningSecret" })
        };

    public ValidateOptionsResult Validate(string? name, TrustedSecretVaultConsumerAuthorizationOptions options)
    {
        if (options?.Entries is null || options.Entries.Count > TrustedSecretVaultConsumerAuthorizationOptions.MaximumEntries)
        {
            return ValidateOptionsResult.Fail(ConfigurationError);
        }

        var modules = new HashSet<string>(StringComparer.Ordinal);
        var clients = new HashSet<Guid>();
        foreach (var entry in options.Entries)
        {
            if (!IsValid(entry) || !modules.Add(entry.ConsumerModule) || !clients.Add(entry.ClientId))
            {
                return ValidateOptionsResult.Fail(ConfigurationError);
            }
        }

        return ValidateOptionsResult.Success;
    }

    private static bool IsValid(TrustedSecretVaultConsumerEntry? entry) =>
        entry is not null
        && entry.ClientId != Guid.Empty
        && AllowedConsumers.TryGetValue(entry.ConsumerModule ?? string.Empty, out var allowed)
        && string.Equals(entry.ServiceName, allowed.ServiceName, StringComparison.Ordinal)
        && string.Equals(entry.LegalEntity, allowed.LegalEntity.ToString(), StringComparison.Ordinal)
        && string.Equals(entry.DelegatedPermission, allowed.DelegatedPermission, StringComparison.Ordinal)
        && entry.AllowedNames is { Count: > 0 }
        && entry.AllowedNames.All(allowedName => allowedName is not null && allowed.AllowedNames.Contains(allowedName))
        && entry.AllowedNames.Distinct(StringComparer.Ordinal).Count() == entry.AllowedNames.Count
        && entry.VerificationGraceNames is not null
        && entry.VerificationGraceNames.All(graceName => graceName is not null
            && allowed.VerificationGraceNames.Contains(graceName)
            && entry.AllowedNames.Contains(graceName, StringComparer.Ordinal))
        && entry.VerificationGraceNames.Distinct(StringComparer.Ordinal).Count() == entry.VerificationGraceNames.Count;
}

/// <summary>What the code allows one consumer module to be configured with.</summary>
public sealed record AllowedConsumer(
    string ServiceName,
    IReadOnlySet<string> AllowedNames,
    TenantSecretLegalEntityRule LegalEntity,
    string DelegatedPermission,
    IReadOnlySet<string> VerificationGraceNames);
