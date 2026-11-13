namespace Diten.Platform.Application.Features.TenantSecrets.Ports;

/// <summary>
/// MOD-0012-FU01 §8.2 — where the master key-encryption keys come from. v1: the Platform host's environment through the
/// MOD-0012 <c>ISecretsProvider</c>; a KMS / HSM adapter replaces the implementation behind this seam (Q-1).
/// </summary>
public interface IKeyEncryptionKeyProvider
{
    /// <summary>The KEK new envelopes are sealed under; false when no KEK is configured (an empty consumer list allows that).</summary>
    bool TryGetCurrent(out TenantSecretMasterKek kek);

    /// <summary>The current or a previous KEK by its id; false when the id is not configured.</summary>
    bool TryGet(string kekId, out TenantSecretMasterKek kek);
}

/// <summary>One master KEK: its id and its 32 bytes. It never prints its material.</summary>
public sealed class TenantSecretMasterKek(string kekId, byte[] material)
{
    public string KekId { get; } = kekId;

    public ReadOnlySpan<byte> Material => material;

    public override string ToString() => $"TenantSecretMasterKek {{ KekId = {KekId} }}";
}

/// <summary>The KEK an operation needs is not configured (§8.6 — HTTP 503 <c>SECRET_KEY_UNAVAILABLE</c>); carries the id only.</summary>
public sealed class TenantSecretKeyUnavailableException(string? kekId)
    : Exception("The key-encryption key is not configured.")
{
    public string? KekId { get; } = kekId;
}

/// <summary>The KEK is known but an authentication tag did not verify (§8.7 — HTTP 500 <c>SECRET_INTEGRITY_FAILED</c>).</summary>
public sealed class TenantSecretIntegrityException(Exception inner)
    : Exception("The tenant secret envelope failed its integrity check.", inner);
