using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.TenantSecrets.Commands;
using Diten.Platform.Application.Features.TenantSecrets.Ports;
using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.TenantSecrets.Handlers.CommandHandlers;

/// <summary>
/// MOD-0012-FU01 §8.5 "Döndür". Idempotent replay → ONE transaction: the caller's own row (another tenant's or module's is
/// not found), not revoked, the expected <c>SecretVersion</c>, the grace rule; a new DEK and envelope under
/// <c>SecretVersion + 1</c>; the previous envelope leaves the live document in this same write unless a verification grace
/// window keeps it; a guarded replace (concurrency <c>Version</c>), the idempotency row and the audit record. No record →
/// no commit (503).
/// </summary>
public sealed class RotateTenantSecretHandler : IRequestHandler<RotateTenantSecretCommand, Response<TenantSecretWriteResult>>
{
    private const TenantSecretCommandOperation Operation = TenantSecretCommandOperation.Rotate;

    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ITransactionalAuditOutboxWriter _auditWriter;
    private readonly ITransactionalAuditRefusalWriter _refusalWriter;
    private readonly ITenantSecretRepository _secrets;
    private readonly ITenantSecretCipher _cipher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<RotateTenantSecretHandler> _logger;

    public RotateTenantSecretHandler(
        IPlatformTransactionExecutor transactions,
        ITransactionalAuditOutboxWriter auditWriter,
        ITransactionalAuditRefusalWriter refusalWriter,
        ITenantSecretRepository secrets,
        ITenantSecretCipher cipher,
        TimeProvider timeProvider,
        ILogger<RotateTenantSecretHandler> logger)
    {
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
        _auditWriter = auditWriter ?? throw new ArgumentNullException(nameof(auditWriter));
        _refusalWriter = refusalWriter ?? throw new ArgumentNullException(nameof(refusalWriter));
        _secrets = secrets ?? throw new ArgumentNullException(nameof(secrets));
        _cipher = cipher ?? throw new ArgumentNullException(nameof(cipher));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Response<TenantSecretWriteResult>> Handle(RotateTenantSecretCommand command, CancellationToken cancellationToken)
    {
        var replay = await ReplayAsync(command, cancellationToken);
        if (replay is not null)
        {
            return replay;
        }

        TenantSecretOutcome<TenantSecretWriteResult> outcome;
        try
        {
            outcome = await _transactions.ExecuteAsync((session, token) => RotateAsync(session, command, token), cancellationToken);
        }
        catch (TenantSecretIdempotencyRaceException)
        {
            return await ReplayAsync(command, cancellationToken)
                ?? TenantSecretCommandSupport.Fail<TenantSecretWriteResult>(
                    409, TenantSecretErrorCodes.IdempotencyKeyReused, "The idempotency key was used for a different request.");
        }
        catch (TenantSecretKeyUnavailableException exception)
        {
            _logger.LogError("Tenant secret rotation: the key-encryption key {KekId} is not configured.", exception.KekId);
            return TenantSecretCommandSupport.Fail<TenantSecretWriteResult>(
                503, TenantSecretErrorCodes.KeyUnavailable, "The key-encryption key is not configured.");
        }
        catch (Exception exception) when (exception is TenantSecretAuditUnavailableException or PlatformTransactionUnavailableException)
        {
            _logger.LogError(exception, "Tenant secret rotation could not be recorded; nothing was written.");
            return TenantSecretCommandSupport.Fail<TenantSecretWriteResult>(
                503, TenantSecretErrorCodes.AuditUnavailable, "The change could not be recorded; nothing was written.");
        }

        if (outcome.Refusal is not null)
        {
            // Two identical requests at once: the one that lost the race is not refused — it gets the winner's answer.
            // A refusal is final only when no request with this idempotency key has committed meanwhile.
            if (await ReplayAsync(command, cancellationToken) is { } committedTwin)
            {
                return committedTwin;
            }

            await TenantSecretCommandSupport.RecordRefusalAsync(_refusalWriter, _transactions, _logger, outcome.Refusal, cancellationToken);
        }

        return outcome.Answer;
    }

    private async Task<TenantSecretOutcome<TenantSecretWriteResult>> RotateAsync(
        IPlatformTransactionSession session, RotateTenantSecretCommand command, CancellationToken cancellationToken)
    {
        var caller = command.Caller;
        var consumer = caller.Consumer;
        var secret = await _secrets.FindAsync(session, caller.TenantId, consumer.ConsumerModule, command.VaultRef, cancellationToken);
        if (secret is null)
        {
            return new TenantSecretOutcome<TenantSecretWriteResult>(
                TenantSecretCommandSupport.NotFound<TenantSecretWriteResult>(), Refusal(caller, 404, TenantSecretErrorCodes.NotFound, null));
        }

        if (secret.State == TenantSecretState.Revoked || secret.IsDeleted)
        {
            return Refused(caller, 409, TenantSecretErrorCodes.Revoked, "The secret is revoked.", secret.Id);
        }

        if (secret.SecretVersion != command.ExpectedSecretVersion)
        {
            return Refused(caller, 409, TenantSecretErrorCodes.VersionConflict, "expectedSecretVersion does not match the secret's version.", secret.Id);
        }

        var keepPrevious = command.PreviousValidForHours > 0;
        if (keepPrevious && !consumer.VerificationGraceNames.Contains(secret.Name))
        {
            return Refused(caller, 422, TenantSecretErrorCodes.GraceNotAllowed, "previousValidForHours is not accepted for this name.", secret.Id);
        }

        var now = TenantSecretCommandSupport.UtcNow(_timeProvider);
        var actor = caller.DelegatedUserId?.ToString("D") ?? string.Empty;
        var before = new TenantSecretSnapshot(secret.State, secret.SecretVersion, secret.SetAt, secret.ExpiresAt, secret.PreviousValidUntil);
        var expectedVersion = secret.Version;

        // The previous envelope leaves the live document in THIS write — kept only inside a verification grace window.
        secret.PreviousCipher = keepPrevious ? secret.Cipher : null;
        secret.PreviousSecretVersion = keepPrevious ? secret.SecretVersion : null;
        secret.PreviousValidUntil = keepPrevious ? now.AddHours(command.PreviousValidForHours) : null;

        secret.SecretVersion += 1;
        secret.SetAt = now;
        secret.SetBy = actor;
        secret.SetByService = consumer.ServiceName;
        secret.ExpiresAt = command.ExpiresAt;
        secret.ModifiedDate = now;
        secret.ModifiedBy = actor;
        secret.Cipher = _cipher.Seal(WriteTenantSecretHandler.SealContext(secret), command.Value);

        if (!await _secrets.ReplaceAsync(session, secret, expectedVersion, cancellationToken))
        {
            return Refused(caller, 409, TenantSecretErrorCodes.VersionConflict, "The secret was changed by another request.", secret.Id);
        }

        var mac = _cipher.ComputeValueMac(caller.TenantId, null, command.Value);
        var result = new TenantSecretWriteResult(secret.Id, secret.SecretVersion, secret.SetAt, secret.ExpiresAt);
        await _secrets.InsertRequestAsync(
            session,
            TenantSecretCommandSupport.Request(caller, command.IdempotencyKey, Operation, mac.KekId, Fingerprint(command, mac.MacHex), 200, result, now),
            cancellationToken);

        bool recorded;
        try
        {
            recorded = await TenantSecretAuditIntent.EnqueueAsync(
                _auditWriter, session, TenantSecretAuditIntent.Rotated(before, secret, caller), cancellationToken);
        }
        catch (InvalidOperationException exception)
        {
            throw new TenantSecretAuditUnavailableException(exception);
        }

        if (!recorded)
        {
            throw new TenantSecretAuditUnavailableException(null);
        }

        return new TenantSecretOutcome<TenantSecretWriteResult>(Response<TenantSecretWriteResult>.Success(result), null);
    }

    private Task<Response<TenantSecretWriteResult>?> ReplayAsync(RotateTenantSecretCommand command, CancellationToken cancellationToken) =>
        TenantSecretCommandSupport.TryReplayAsync<TenantSecretWriteResult>(
            _secrets,
            command.Caller,
            command.IdempotencyKey,
            Operation,
            kekId => Fingerprint(command, _cipher.ComputeValueMac(command.Caller.TenantId, kekId, command.Value).MacHex),
            cancellationToken);

    private static string Fingerprint(RotateTenantSecretCommand command, string valueMacHex) =>
        TenantSecretCommandSupport.Fingerprint(
            Operation,
            valueMacHex,
            command.VaultRef,
            command.ExpectedSecretVersion.ToString(System.Globalization.CultureInfo.InvariantCulture),
            TenantSecretCommandSupport.Iso(command.ExpiresAt),
            command.PreviousValidForHours.ToString(System.Globalization.CultureInfo.InvariantCulture));

    private static TenantSecretOutcome<TenantSecretWriteResult> Refused(
        TenantSecretCaller caller, int statusCode, string reasonCode, string message, string vaultRef) =>
        new(TenantSecretCommandSupport.Fail<TenantSecretWriteResult>(statusCode, reasonCode, message),
            Refusal(caller, statusCode, reasonCode, vaultRef));

    private static TenantSecretRefusal Refusal(TenantSecretCaller caller, int statusCode, string reasonCode, string? vaultRef) =>
        TenantSecretCommandSupport.Refusal(caller, TenantSecretAuditIntent.RotateRequestType, AuditOperation.Update, statusCode, reasonCode, vaultRef);
}
