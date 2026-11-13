using Diten.Platform.Application.Common;
using Diten.Platform.Application.Contracts.Audit;
using Diten.Platform.Application.Features.TenantSecrets.Commands;
using Diten.Platform.Domain.Entities.TenantSecrets;
using Diten.Platform.Domain.Enums;
using Diten.Platform.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.Platform.Application.Features.TenantSecrets.Handlers.CommandHandlers;

/// <summary>
/// MOD-0012-FU01 §8.5 "İptal" — SOFT: <c>State = Revoked</c>, <c>IsDeleted = true</c>, <c>DeletedAt</c>, who / when / why;
/// both envelopes leave the live document; the row stays. One transaction with the idempotency row and the audit record;
/// no record → no commit (503). There is no physical delete anywhere in this feature.
/// </summary>
public sealed class RevokeTenantSecretHandler : IRequestHandler<RevokeTenantSecretCommand, Response<TenantSecretRevokeResult>>
{
    private const TenantSecretCommandOperation Operation = TenantSecretCommandOperation.Revoke;

    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ITransactionalAuditOutboxWriter _auditWriter;
    private readonly ITransactionalAuditRefusalWriter _refusalWriter;
    private readonly ITenantSecretRepository _secrets;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<RevokeTenantSecretHandler> _logger;

    public RevokeTenantSecretHandler(
        IPlatformTransactionExecutor transactions,
        ITransactionalAuditOutboxWriter auditWriter,
        ITransactionalAuditRefusalWriter refusalWriter,
        ITenantSecretRepository secrets,
        TimeProvider timeProvider,
        ILogger<RevokeTenantSecretHandler> logger)
    {
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
        _auditWriter = auditWriter ?? throw new ArgumentNullException(nameof(auditWriter));
        _refusalWriter = refusalWriter ?? throw new ArgumentNullException(nameof(refusalWriter));
        _secrets = secrets ?? throw new ArgumentNullException(nameof(secrets));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Response<TenantSecretRevokeResult>> Handle(RevokeTenantSecretCommand command, CancellationToken cancellationToken)
    {
        var replay = await ReplayAsync(command, cancellationToken);
        if (replay is not null)
        {
            return replay;
        }

        TenantSecretOutcome<TenantSecretRevokeResult> outcome;
        try
        {
            outcome = await _transactions.ExecuteAsync((session, token) => RevokeAsync(session, command, token), cancellationToken);
        }
        catch (TenantSecretIdempotencyRaceException)
        {
            return await ReplayAsync(command, cancellationToken)
                ?? TenantSecretCommandSupport.Fail<TenantSecretRevokeResult>(
                    409, TenantSecretErrorCodes.IdempotencyKeyReused, "The idempotency key was used for a different request.");
        }
        catch (Exception exception) when (exception is TenantSecretAuditUnavailableException or PlatformTransactionUnavailableException)
        {
            _logger.LogError(exception, "Tenant secret revocation could not be recorded; nothing was written.");
            return TenantSecretCommandSupport.Fail<TenantSecretRevokeResult>(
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

    private async Task<TenantSecretOutcome<TenantSecretRevokeResult>> RevokeAsync(
        IPlatformTransactionSession session, RevokeTenantSecretCommand command, CancellationToken cancellationToken)
    {
        var caller = command.Caller;
        var consumer = caller.Consumer;
        var secret = await _secrets.FindAsync(session, caller.TenantId, consumer.ConsumerModule, command.VaultRef, cancellationToken);
        if (secret is null)
        {
            return new TenantSecretOutcome<TenantSecretRevokeResult>(
                TenantSecretCommandSupport.NotFound<TenantSecretRevokeResult>(), Refusal(caller, 404, TenantSecretErrorCodes.NotFound, null));
        }

        if (secret.State == TenantSecretState.Revoked || secret.IsDeleted)
        {
            return Refused(caller, 409, TenantSecretErrorCodes.Revoked, "The secret is already revoked.", secret.Id);
        }

        if (secret.SecretVersion != command.ExpectedSecretVersion)
        {
            return Refused(caller, 409, TenantSecretErrorCodes.VersionConflict, "expectedSecretVersion does not match the secret's version.", secret.Id);
        }

        var now = TenantSecretCommandSupport.UtcNow(_timeProvider);
        var actor = caller.DelegatedUserId?.ToString("D") ?? string.Empty;
        var before = new TenantSecretSnapshot(secret.State, secret.SecretVersion, secret.SetAt, secret.ExpiresAt, secret.PreviousValidUntil);
        var expectedVersion = secret.Version;

        // Soft delete: the row stays as meta; the envelopes leave the live document.
        secret.State = TenantSecretState.Revoked;
        secret.IsDeleted = true;
        secret.DeletedAt = now;
        secret.RevokedAt = now;
        secret.RevokedBy = actor;
        secret.RevokeReason = command.Reason.Trim();
        secret.Cipher = null;
        secret.PreviousCipher = null;
        secret.PreviousSecretVersion = null;
        secret.PreviousValidUntil = null;
        secret.ModifiedDate = now;
        secret.ModifiedBy = actor;

        if (!await _secrets.ReplaceAsync(session, secret, expectedVersion, cancellationToken))
        {
            return Refused(caller, 409, TenantSecretErrorCodes.VersionConflict, "The secret was changed by another request.", secret.Id);
        }

        var result = new TenantSecretRevokeResult(secret.Id, secret.State.ToString(), secret.SecretVersion, now);
        await _secrets.InsertRequestAsync(
            session,
            TenantSecretCommandSupport.Request(
                caller, command.IdempotencyKey, Operation, TenantSecretCommandSupport.NoFingerprintKek, Fingerprint(command), 200, result, now),
            cancellationToken);

        bool recorded;
        try
        {
            recorded = await TenantSecretAuditIntent.EnqueueAsync(
                _auditWriter, session, TenantSecretAuditIntent.Revoked(before, secret, caller), cancellationToken);
        }
        catch (InvalidOperationException exception)
        {
            throw new TenantSecretAuditUnavailableException(exception);
        }

        if (!recorded)
        {
            throw new TenantSecretAuditUnavailableException(null);
        }

        return new TenantSecretOutcome<TenantSecretRevokeResult>(Response<TenantSecretRevokeResult>.Success(result), null);
    }

    private Task<Response<TenantSecretRevokeResult>?> ReplayAsync(RevokeTenantSecretCommand command, CancellationToken cancellationToken) =>
        TenantSecretCommandSupport.TryReplayAsync<TenantSecretRevokeResult>(
            _secrets, command.Caller, command.IdempotencyKey, Operation, _ => Fingerprint(command), cancellationToken);

    private static string Fingerprint(RevokeTenantSecretCommand command) =>
        TenantSecretCommandSupport.Fingerprint(
            Operation,
            null,
            command.VaultRef,
            command.ExpectedSecretVersion.ToString(System.Globalization.CultureInfo.InvariantCulture),
            command.Reason.Trim());

    private static TenantSecretOutcome<TenantSecretRevokeResult> Refused(
        TenantSecretCaller caller, int statusCode, string reasonCode, string message, string vaultRef) =>
        new(TenantSecretCommandSupport.Fail<TenantSecretRevokeResult>(statusCode, reasonCode, message),
            Refusal(caller, statusCode, reasonCode, vaultRef));

    private static TenantSecretRefusal Refusal(TenantSecretCaller caller, int statusCode, string reasonCode, string? vaultRef) =>
        TenantSecretCommandSupport.Refusal(caller, TenantSecretAuditIntent.RevokeRequestType, AuditOperation.Revoke, statusCode, reasonCode, vaultRef);
}
