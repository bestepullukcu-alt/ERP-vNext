using MongoDB.Bson.Serialization.Attributes;

namespace Diten.Platform.Domain.Entities.TenantSecrets;

public enum TenantSecretCommandOperation
{
    Write = 1,
    Rotate = 2,
    Revoke = 3
}

/// <summary>
/// MOD-0012-FU01 §4.2 — the idempotency row of one write / rotate / revoke, unique per (tenant, client, key), kept 24 hours.
/// <see cref="RequestFingerprint"/> is a SHA-256 over the canonical meta fields and an HMAC of the value under the tenant's
/// idempotency key (derived from the KEK named by <see cref="FingerprintKekId"/>): no plain value, no plain digest of it.
/// <see cref="ResponseBody"/> is the meta answer only.
/// </summary>
public sealed class TenantSecretCommandRequest
{
    [BsonId]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public Guid TenantId { get; set; }
    public Guid ClientId { get; set; }
    public string IdempotencyKey { get; set; } = string.Empty;
    public TenantSecretCommandOperation Operation { get; set; }
    public string FingerprintKekId { get; set; } = string.Empty;
    public string RequestFingerprint { get; set; } = string.Empty;
    public int ResponseStatus { get; set; }
    public string ResponseBody { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
