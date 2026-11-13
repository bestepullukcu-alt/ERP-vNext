using Diten.Platform.Domain.Entities.TenantSecrets;

namespace Diten.Platform.Application.Features.TenantSecrets.Ports;

/// <summary>
/// MOD-0012-FU01 §8.2 — envelope encryption of one secret value. Handlers never encrypt; they call this port (the
/// cryptography lives in Infrastructure). The KEK is found from the record's tenant through <see cref="IKeyEncryptionKeyProvider"/>.
/// </summary>
public interface ITenantSecretCipher
{
    /// <summary>A new random DEK, the value under it, the DEK under the tenant KEK derived from the CURRENT master KEK.</summary>
    /// <exception cref="TenantSecretKeyUnavailableException">No current KEK is configured.</exception>
    TenantSecretCipherEnvelope Seal(TenantSecretSealContext context, SensitiveSecretValue value);

    /// <exception cref="TenantSecretKeyUnavailableException">The envelope's <c>KekId</c> is not configured.</exception>
    /// <exception cref="TenantSecretIntegrityException">A tag did not verify (tampering, transplant, another KEK under the same id).</exception>
    SensitiveSecretValue Open(TenantSecretSealContext context, TenantSecretCipherEnvelope envelope);

    /// <summary>
    /// HMAC-SHA256 of the value under the tenant's idempotency key, derived from the master KEK named by
    /// <paramref name="kekId"/> (null: the current one). Returns the id actually used and the MAC as lower-case hex.
    /// </summary>
    /// <exception cref="TenantSecretKeyUnavailableException">That KEK is not configured.</exception>
    TenantSecretValueMac ComputeValueMac(Guid tenantId, string? kekId, SensitiveSecretValue value);
}

/// <summary>Everything the value's additional authenticated data binds (§8.2): a changed field makes the value unreadable.</summary>
public sealed record TenantSecretSealContext(
    string Id,
    Guid TenantId,
    Guid? LegalEntityId,
    string OwnerModule,
    string ScopeRef,
    string Name,
    int SecretVersion);

public sealed record TenantSecretValueMac(string KekId, string MacHex);
