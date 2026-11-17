using System.Text;
using System.Text.Json.Serialization;

namespace Diten.Platform.Application.Features.TenantSecrets;

// MOD-0012-FU01 §10 — every DTO of the tenant secret vault, in one file. No type here carries a value, an envelope or a
// byte array (TenantSecretDtoShapeTests) — except the resolve answer (DL-2) and its previous-value part, by name.

/// <summary>§12 <c>use</c> — what the caller resolves the value for. Only <see cref="Verify"/> ever gets a previous value.</summary>
public enum TenantSecretUse
{
    Use = 1,
    Verify = 2
}

/// <summary>
/// DL-2 — the answer of <c>POST …/{vaultRef}/resolve</c> (200): the ONE DTO that carries a value. It carries it only to be
/// written as JSON; printed, the value is <c>[REDACTED]</c>. <see cref="Previous"/> is written only when it is there
/// (<c>use = Verify</c> inside a verification grace window) — otherwise the member is absent, not null.
/// </summary>
public sealed record TenantSecretResolveResult(string Value, int SecretVersion, DateTime? ExpiresAt)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TenantSecretResolvePreviousResult? Previous { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Value = ").Append(SensitiveSecretValue.Redacted)
            .Append(", SecretVersion = ").Append(SecretVersion)
            .Append(", ExpiresAt = ").Append(ExpiresAt)
            .Append(", Previous = ").Append(Previous);
        return true;
    }
}

/// <summary>DL-2 — the value before the last rotation, readable until <see cref="ValidUntil"/> for verification only (§8.5).</summary>
public sealed record TenantSecretResolvePreviousResult(string Value, int SecretVersion, DateTime ValidUntil)
{
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append("Value = ").Append(SensitiveSecretValue.Redacted)
            .Append(", SecretVersion = ").Append(SecretVersion)
            .Append(", ValidUntil = ").Append(ValidUntil);
        return true;
    }
}

/// <summary>The answer of a write (201) and of a rotation (200).</summary>
public sealed record TenantSecretWriteResult(string VaultRef, int SecretVersion, DateTime SetAt, DateTime? ExpiresAt);

/// <summary>The answer of a revocation.</summary>
public sealed record TenantSecretRevokeResult(string VaultRef, string State, int SecretVersion, DateTime RevokedAt);

/// <summary>§15 — what <c>GET …/{vaultRef}/metadata</c> returns. <c>State</c> is <c>Active</c>, <c>Revoked</c> or the computed <c>Expired</c>.</summary>
public sealed record TenantSecretMetadataDto(
    string VaultRef,
    string Name,
    string State,
    int SecretVersion,
    DateTime SetAt,
    string SetBy,
    DateTime? ExpiresAt);

public enum TenantSecretLegalEntityRule
{
    Required = 1,
    Forbidden = 2
}

/// <summary>
/// The consumer entry the caller's service token resolved to (§8.3) — from the list fixed in code, never from the request.
/// </summary>
public sealed record TenantSecretConsumer(
    string ConsumerModule,
    string ServiceName,
    Guid ClientId,
    IReadOnlySet<string> AllowedNames,
    TenantSecretLegalEntityRule LegalEntity,
    IReadOnlySet<string> VerificationGraceNames);

/// <summary>
/// Who is calling: the tenant of the service token (the ONLY source of the tenant), the consumer entry of its client, and —
/// on the writing endpoints — the delegated user the change is made for.
/// </summary>
public sealed record TenantSecretCaller(Guid TenantId, TenantSecretConsumer Consumer, Guid? DelegatedUserId);
