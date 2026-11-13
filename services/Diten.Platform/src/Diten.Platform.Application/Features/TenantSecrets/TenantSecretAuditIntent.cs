using System.Globalization;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;

namespace Diten.Platform.Application.Features.TenantSecrets;

/// <summary>
/// MOD-0012-FU01 §21 — the tenant-secret audit records, said as INTENTS on the in-transaction door
/// (<c>CanonicalTransactionalAuditOutboxWriter</c>; trail <c>platform-islem-ici</c>, CT decision Q-5). A static intent
/// class, not a service (<c>RecordCodeAuditIntent</c> emsali): every writing handler holds
/// <see cref="ITransactionalAuditOutboxWriter"/> in its own constructor and passes it here.
/// <para>Never recorded: the value, the ciphertext, the wrapped DEK, nonces, tags, the idempotency HMAC, the delegated
/// user's token.</para>
/// <para>The door's source-service set is closed (<c>TransactionOwnedAuditSourceServices</c>, MOD-0040-FU02) and does not
/// name the vault's consumer service; the record therefore keeps the door's default source service and carries the
/// verified caller in <c>Metadata.CallerService</c> / <c>Metadata.OwnerModule</c> / <c>Metadata.ClientId</c>.</para>
/// <para>The business version is recorded under the state key <c>Version</c>: the central redactor (MOD-0021,
/// <c>SensitiveFieldRedactionRegistry</c>) masks every key that contains "secret", so a key named <c>SecretVersion</c> would be
/// delivered as <c>[REDACTED]</c>.</para>
/// </summary>
public static class TenantSecretAuditIntent
{
    public const string SourceModule = "MOD-0012-FU01";
    public const string EntityType = "TenantSecret";

    public const string WriteRequestType = "WriteTenantSecretCommand";
    public const string RotateRequestType = "RotateTenantSecretCommand";
    public const string RevokeRequestType = "RevokeTenantSecretCommand";

    public const string WrittenEventName = "platform.tenant-secret.written";
    public const string RotatedEventName = "platform.tenant-secret.rotated";
    public const string RevokedEventName = "platform.tenant-secret.revoked";
    public const string WriteRefusedEventName = "platform.tenant-secret.write-refused";

    /// <summary>A write, a rotation or a revocation — in the secret's own transaction (no record, no change).</summary>
    public static Task<bool> EnqueueAsync(
        ITransactionalAuditOutboxWriter writer,
        IPlatformTransactionSession session,
        TenantSecretAuditRecord record,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(record);
        var metadata = CallerMetadata(record.EventName, record.Caller);
        foreach (var pair in record.Metadata ?? new Dictionary<string, object?>())
        {
            metadata[pair.Key] = pair.Value;
        }

        return writer.TryEnqueueAsync(session, new AuditOutboxWriteRequest
        {
            TenantId = record.Caller.TenantId,
            CorrelationId = Guid.NewGuid(),
            IdempotencyKey = $"tenant-secret:{record.EventName}:{record.VaultRef}:{record.SecretVersion.ToString(CultureInfo.InvariantCulture)}",
            RequestType = record.RequestType,
            Operation = record.Operation,
            EntityType = EntityType,
            EntityId = Guid.TryParse(record.VaultRef, out var entityId) ? entityId : null,
            Intent = new TransactionOwnedAuditIntent
            {
                Category = AuditCategory.Security,
                TargetTenantId = record.Caller.TenantId,
                SourceModule = SourceModule,
                BeforeState = record.BeforeState,
                AfterState = record.AfterState,
                Metadata = metadata
            }
        }, cancellationToken);
    }

    /// <summary>A refused write / rotation / revocation — in its OWN short transaction; <c>Denied</c> or <c>Failed</c>.</summary>
    public static Task<bool> EnqueueRefusalAsync(
        ITransactionalAuditRefusalWriter writer,
        IPlatformTransactionExecutor transactions,
        TenantSecretRefusal refusal,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(writer);
        ArgumentNullException.ThrowIfNull(transactions);
        ArgumentNullException.ThrowIfNull(refusal);

        var metadata = new Dictionary<string, object?>
        {
            ["EventName"] = WriteRefusedEventName,
            ["ReasonCode"] = refusal.ReasonCode,
            ["HttpStatus"] = refusal.HttpStatus
        };
        if (refusal.CallerService is not null)
        {
            metadata["CallerService"] = refusal.CallerService;
        }

        if (refusal.OwnerModule is not null)
        {
            metadata["OwnerModule"] = refusal.OwnerModule;
        }

        if (refusal.ClientId is { } clientId)
        {
            metadata["ClientId"] = clientId.ToString("D");
        }

        var request = new AuditOutboxWriteRequest
        {
            TenantId = refusal.TenantId,
            CorrelationId = Guid.NewGuid(),
            IdempotencyKey = $"tenant-secret:refused:{Guid.NewGuid():N}",
            RequestType = refusal.RequestType,
            Operation = refusal.Operation,
            EntityType = EntityType,
            EntityId = Guid.TryParse(refusal.VaultRef, out var entityId) ? entityId : null,
            Intent = new TransactionOwnedAuditIntent
            {
                Category = AuditCategory.Security,
                TargetTenantId = refusal.TenantId,
                SourceModule = SourceModule,
                Metadata = metadata
            }
        };
        return transactions.ExecuteAsync(
            (session, token) => writer.TryEnqueueRefusalAsync(session, request, refusal.Outcome, token),
            cancellationToken);
    }

    public static TenantSecretAuditRecord Written(TenantSecret secret, TenantSecretCaller caller) =>
        new(caller, secret.Id, secret.SecretVersion, WriteRequestType, WrittenEventName, AuditOperation.Create,
            null,
            new Dictionary<string, object?>
            {
                ["OwnerModule"] = secret.OwnerModule,
                ["LegalEntityId"] = secret.LegalEntityId?.ToString("D"),
                ["ScopeRef"] = secret.ScopeRef,
                ["Name"] = secret.Name,
                ["Version"] = secret.SecretVersion,
                ["ExpiresAt"] = Iso(secret.ExpiresAt),
                ["KekId"] = secret.Cipher?.KekId
            },
            null);

    public static TenantSecretAuditRecord Rotated(TenantSecretSnapshot before, TenantSecret after, TenantSecretCaller caller) =>
        new(caller, after.Id, after.SecretVersion, RotateRequestType, RotatedEventName, AuditOperation.Update,
            RotationState(before.SecretVersion, before.SetAt, before.ExpiresAt, before.PreviousValidUntil),
            RotationState(after.SecretVersion, after.SetAt, after.ExpiresAt, after.PreviousValidUntil),
            null);

    public static TenantSecretAuditRecord Revoked(TenantSecretSnapshot before, TenantSecret after, TenantSecretCaller caller) =>
        new(caller, after.Id, after.SecretVersion, RevokeRequestType, RevokedEventName, AuditOperation.Revoke,
            new Dictionary<string, object?> { ["State"] = before.State.ToString() },
            new Dictionary<string, object?> { ["State"] = after.State.ToString() },
            new Dictionary<string, object?> { ["RevokeReason"] = after.RevokeReason });

    private static Dictionary<string, object?> RotationState(
        int secretVersion, DateTime setAt, DateTime? expiresAt, DateTime? previousValidUntil) => new()
        {
            ["Version"] = secretVersion,
            ["SetAt"] = Iso(setAt),
            ["ExpiresAt"] = Iso(expiresAt),
            ["PreviousValidUntil"] = Iso(previousValidUntil)
        };

    private static Dictionary<string, object?> CallerMetadata(string eventName, TenantSecretCaller caller) => new()
    {
        ["EventName"] = eventName,
        ["CallerService"] = caller.Consumer.ServiceName,
        ["OwnerModule"] = caller.Consumer.ConsumerModule,
        ["ClientId"] = caller.Consumer.ClientId.ToString("D")
    };

    private static string? Iso(DateTime? value) =>
        value is { } utc ? DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToString("O", CultureInfo.InvariantCulture) : null;
}

/// <summary>One successful change as §21 records it; the states are meta only.</summary>
public sealed record TenantSecretAuditRecord(
    TenantSecretCaller Caller,
    string VaultRef,
    int SecretVersion,
    string RequestType,
    string EventName,
    AuditOperation Operation,
    IReadOnlyDictionary<string, object?>? BeforeState,
    IReadOnlyDictionary<string, object?>? AfterState,
    IReadOnlyDictionary<string, object?>? Metadata);

/// <summary>What a rotation / revocation found before it changed the row.</summary>
public sealed record TenantSecretSnapshot(
    TenantSecretState State,
    int SecretVersion,
    DateTime SetAt,
    DateTime? ExpiresAt,
    DateTime? PreviousValidUntil);

/// <summary>
/// One refused write / rotation / revocation. Filed under the service token's tenant. <see cref="VaultRef"/> only when the
/// row was found for this caller; the caller facts only when the service token's client resolved to a consumer entry.
/// </summary>
public sealed record TenantSecretRefusal(
    Guid TenantId,
    string RequestType,
    AuditOperation Operation,
    AuditOutcome Outcome,
    string ReasonCode,
    int HttpStatus,
    string? VaultRef,
    string? OwnerModule,
    string? CallerService,
    Guid? ClientId);
