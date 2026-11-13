using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.Audit;
using Diten.Platform.Application.Features.TenantSecrets.Ports;
using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.TenantSecrets;

/// <summary>The in-transaction audit record could not be written: the transaction must not commit (HTTP 503).</summary>
public sealed class TenantSecretAuditUnavailableException(Exception? inner)
    : Exception("The tenant secret audit record could not be written.", inner);

/// <summary>
/// MOD-0012-FU01 — what the three writing handlers share: the idempotency fingerprint and replay (§4.2, AC-12), the
/// refusal record (§21) and the answer shapes. The success record is NOT here: each handler calls
/// <c>TenantSecretAuditIntent.EnqueueAsync</c> itself, inside its own transaction.
/// </summary>
internal static class TenantSecretCommandSupport
{
    /// <summary>The revocation carries no value, so its fingerprint needs no KEK.</summary>
    public const string NoFingerprintKek = "none";

    /// <summary>Now, to the millisecond MongoDB keeps — so an answer and its later read agree.</summary>
    public static DateTime UtcNow(TimeProvider timeProvider)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        return new DateTime(now.Ticks - (now.Ticks % TimeSpan.TicksPerMillisecond), DateTimeKind.Utc);
    }

    /// <summary>
    /// SHA-256 over the canonical meta fields and the value's HMAC (never the value, never a plain digest of it). Each
    /// part is length-prefixed, so two different field lists cannot produce the same bytes.
    /// </summary>
    public static string Fingerprint(TenantSecretCommandOperation operation, string? valueMacHex, params string?[] fields)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Append(hash, operation.ToString());
        foreach (var field in fields)
        {
            Append(hash, field ?? string.Empty);
        }

        Append(hash, valueMacHex ?? string.Empty);
        return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
    }

    public static string? Iso(DateTime? value) =>
        value is { } utc ? DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToString("O", CultureInfo.InvariantCulture) : null;

    /// <summary>
    /// The answer of an earlier request with the same (tenant, client, key), or null when there is none. The fingerprint
    /// is recomputed with the KEK the stored row names (<c>FingerprintKekId</c>) — not with the current one — so a
    /// repetition after a KEK rotation still matches; when that KEK is no longer configured the answer is 503, not a false 409.
    /// </summary>
    public static async Task<Response<T>?> TryReplayAsync<T>(
        ITenantSecretRepository secrets,
        TenantSecretCaller caller,
        string idempotencyKey,
        TenantSecretCommandOperation operation,
        Func<string, string> fingerprintForKek,
        CancellationToken cancellationToken)
    {
        var existing = await secrets.FindRequestAsync(caller.TenantId, caller.Consumer.ClientId, idempotencyKey, cancellationToken);
        if (existing is null)
        {
            return null;
        }

        string fingerprint;
        try
        {
            fingerprint = fingerprintForKek(existing.FingerprintKekId);
        }
        catch (TenantSecretKeyUnavailableException)
        {
            return Fail<T>(503, TenantSecretErrorCodes.KeyUnavailable, "The key-encryption key of the earlier request is not configured.");
        }

        if (existing.Operation != operation
            || !CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(fingerprint), Encoding.ASCII.GetBytes(existing.RequestFingerprint)))
        {
            return Fail<T>(409, TenantSecretErrorCodes.IdempotencyKeyReused, "The idempotency key was used for a different request.");
        }

        var data = JsonSerializer.Deserialize<T>(existing.ResponseBody)
            ?? throw new InvalidOperationException("The stored tenant secret answer could not be read.");
        return Response<T>.Success(data, existing.ResponseStatus);
    }

    public static TenantSecretCommandRequest Request<T>(
        TenantSecretCaller caller,
        string idempotencyKey,
        TenantSecretCommandOperation operation,
        string fingerprintKekId,
        string fingerprint,
        int responseStatus,
        T result,
        DateTime now) => new()
        {
            TenantId = caller.TenantId,
            ClientId = caller.Consumer.ClientId,
            IdempotencyKey = idempotencyKey,
            Operation = operation,
            FingerprintKekId = fingerprintKekId,
            RequestFingerprint = fingerprint,
            ResponseStatus = responseStatus,
            ResponseBody = JsonSerializer.Serialize(result),
            CreatedAt = now
        };

    public static Response<T> Fail<T>(int statusCode, string reasonCode, string message) =>
        Response<T>.Fail(message, statusCode, reasonCode);

    public static Response<T> NotFound<T>() =>
        Response<T>.Fail(TenantSecretErrorCodes.NotFoundMessage, 404, TenantSecretErrorCodes.NotFound);

    public static TenantSecretRefusal Refusal(
        TenantSecretCaller caller, string requestType, AuditOperation operation, int httpStatus, string reasonCode, string? vaultRef) =>
        new(caller.TenantId, requestType, operation, AuditOutcome.Failed, reasonCode, httpStatus, vaultRef,
            caller.Consumer.ConsumerModule, caller.Consumer.ServiceName, caller.Consumer.ClientId);

    /// <summary>The refusal's record, in its own short transaction. A record that cannot be written is logged; the answer stands.</summary>
    public static async Task RecordRefusalAsync(
        ITransactionalAuditRefusalWriter writer,
        IPlatformTransactionExecutor transactions,
        ILogger logger,
        TenantSecretRefusal refusal,
        CancellationToken cancellationToken)
    {
        logger.LogWarning(
            "Tenant secret {RequestType} refused: {ReasonCode}; tenant {TenantId}, owner module {OwnerModule}.",
            refusal.RequestType, refusal.ReasonCode, refusal.TenantId, refusal.OwnerModule);
        try
        {
            if (!await TenantSecretAuditIntent.EnqueueRefusalAsync(writer, transactions, refusal, cancellationToken))
            {
                logger.LogWarning("Tenant secret refusal record was not inserted.");
            }
        }
        catch (Exception exception) when (exception is TransactionOwnedAuditRefusedException or PlatformTransactionUnavailableException)
        {
            logger.LogWarning(exception, "Tenant secret refusal record could not be written; the answer stands.");
        }
    }

    private static void Append(IncrementalHash hash, string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        Span<byte> length = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(length, bytes.Length);
        hash.AppendData(length);
        hash.AppendData(bytes);
    }
}

/// <summary>What a transaction body decided: the answer, and — for a refusal — the record to file after the transaction.</summary>
internal sealed record TenantSecretOutcome<T>(Response<T> Answer, TenantSecretRefusal? Refusal);
