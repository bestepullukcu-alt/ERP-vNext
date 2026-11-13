using Diten.Platform.Domain.Common;

namespace Diten.Platform.Domain.Entities.TenantSecrets;

/// <summary>Stored states only; <c>Expired</c> is never stored — it is computed from <see cref="TenantSecret.ExpiresAt"/> at read time.</summary>
public enum TenantSecretState
{
    Active = 1,
    Revoked = 2
}

/// <summary>
/// MOD-0012-FU01 §4.1 — one tenant secret: the META of a credential a tenant module keeps for an outside system, and its
/// envelope-encrypted value. The plain value is never a member of this type. <see cref="BaseEntity.Id"/> is the opaque
/// <c>vaultRef</c> the consumer stores. The business version is <see cref="SecretVersion"/>; <see cref="Version"/> is only
/// optimistic concurrency. Revocation is soft (<see cref="IsDeleted"/>); the envelopes leave the live document with it.
/// </summary>
public sealed class TenantSecret : BaseEntity
{
    public Guid TenantId { get; set; }
    public Guid? LegalEntityId { get; set; }
    public string OwnerModule { get; set; } = string.Empty;
    public string ScopeRef { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public TenantSecretState State { get; set; } = TenantSecretState.Active;
    public int SecretVersion { get; set; } = 1;
    public DateTime SetAt { get; set; }
    public string SetBy { get; set; } = string.Empty;
    public string SetByService { get; set; } = string.Empty;
    public DateTime? ExpiresAt { get; set; }
    public TenantSecretCipherEnvelope? Cipher { get; set; }
    public TenantSecretCipherEnvelope? PreviousCipher { get; set; }
    public int? PreviousSecretVersion { get; set; }
    public DateTime? PreviousValidUntil { get; set; }
    public DateTime? RevokedAt { get; set; }
    public string? RevokedBy { get; set; }
    public string? RevokeReason { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public long Version { get; set; } = 1;
}
