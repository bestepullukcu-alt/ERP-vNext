namespace Diten.Platform.Domain.Entities.TenantSecrets;

/// <summary>
/// MOD-0012-FU01 §4.1 / §8.2 — the envelope of one secret value: the value under a random per-write DEK (AES-256-GCM), the
/// DEK wrapped under the tenant's derived KEK (AES-256-GCM). Nothing here is the plain value or a key in the clear.
/// </summary>
public sealed class TenantSecretCipherEnvelope
{
    public const string AlgorithmV1 = "A256GCM-ENV-1";

    public string Alg { get; set; } = AlgorithmV1;
    public string KekId { get; set; } = string.Empty;
    public byte[] WrappedDek { get; set; } = [];
    public byte[] DekNonce { get; set; } = [];
    public byte[] DekTag { get; set; } = [];
    public byte[] ValueNonce { get; set; } = [];
    public byte[] Ciphertext { get; set; } = [];
    public byte[] ValueTag { get; set; } = [];
}
