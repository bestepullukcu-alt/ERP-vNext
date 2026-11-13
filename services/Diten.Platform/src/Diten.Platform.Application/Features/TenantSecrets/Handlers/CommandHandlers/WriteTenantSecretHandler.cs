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
/// MOD-0012-FU01 §8.5 "Yaz". Order: idempotent replay → the consumer entry's rules (name, legal entity) → ONE transaction:
/// no live row for the key, seal (a new DEK under the tenant KEK), insert the row, insert the idempotency row, and the
/// audit record on the in-transaction door. If the record is not written the transaction does not commit (503). A refusal
/// is recorded in its own short transaction. The value is never logged, stored in the clear or returned.
/// </summary>
public sealed class WriteTenantSecretHandler : IRequestHandler<WriteTenantSecretCommand, Response<TenantSecretWriteResult>>
{
    private const TenantSecretCommandOperation Operation = TenantSecretCommandOperation.Write;

    private readonly IPlatformTransactionExecutor _transactions;
    private readonly ITransactionalAuditOutboxWriter _auditWriter;
    private readonly ITransactionalAuditRefusalWriter _refusalWriter;
    private readonly ITenantSecretRepository _secrets;
    private readonly ITenantSecretCipher _cipher;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<WriteTenantSecretHandler> _logger;

    public WriteTenantSecretHandler(
        IPlatformTransactionExecutor transactions,
        ITransactionalAuditOutboxWriter auditWriter,
        ITransactionalAuditRefusalWriter refusalWriter,
        ITenantSecretRepository secrets,
        ITenantSecretCipher cipher,
        TimeProvider timeProvider,
        ILogger<WriteTenantSecretHandler> logger)
    {
        _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
        _auditWriter = auditWriter ?? throw new ArgumentNullException(nameof(auditWriter));
        _refusalWriter = refusalWriter ?? throw new ArgumentNullException(nameof(refusalWriter));
        _secrets = secrets ?? throw new ArgumentNullException(nameof(secrets));
        _cipher = cipher ?? throw new ArgumentNullException(nameof(cipher));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Response<TenantSecretWriteResult>> Handle(WriteTenantSecretCommand command, CancellationToken cancellationToken)
    {
        var caller = command.Caller;
        var consumer = caller.Consumer;

        var replay = await ReplayAsync(command, cancellationToken);
        if (replay is not null)
        {
            return replay;
        }

        if (!consumer.AllowedNames.Contains(command.Name))
        {
            return await RefuseAsync(caller, 422, TenantSecretErrorCodes.NameNotAllowed,
                "name is not in the consumer's allowed set.", cancellationToken);
        }

        if (consumer.LegalEntity == TenantSecretLegalEntityRule.Required && (command.LegalEntityId ?? Guid.Empty) == Guid.Empty)
        {
            return await RefuseAsync(caller, 422, TenantSecretErrorCodes.LegalEntityRequired,
                "legalEntityId is required for this consumer.", cancellationToken);
        }

        if (consumer.LegalEntity == TenantSecretLegalEntityRule.Forbidden && command.LegalEntityId is not null)
        {
            return await RefuseAsync(caller, 422, TenantSecretErrorCodes.LegalEntityForbidden,
                "legalEntityId is not accepted for this consumer.", cancellationToken);
        }

        TenantSecretOutcome<TenantSecretWriteResult> outcome;
        try
        {
            outcome = await _transactions.ExecuteAsync((session, token) => WriteAsync(session, command, token), cancellationToken);
        }
        catch (TenantSecretDuplicateKeyException)
        {
            return await ReplayAsync(command, cancellationToken) ?? await RefuseAsync(caller, 409, TenantSecretErrorCodes.AlreadyExists,
                "A live secret with this key already exists; rotate it instead.", cancellationToken);
        }
        catch (TenantSecretIdempotencyRaceException)
        {
            return await ReplayAsync(command, cancellationToken)
                ?? TenantSecretCommandSupport.Fail<TenantSecretWriteResult>(
                    409, TenantSecretErrorCodes.IdempotencyKeyReused, "The idempotency key was used for a different request.");
        }
        catch (TenantSecretKeyUnavailableException exception)
        {
            _logger.LogError("Tenant secret write: the key-encryption key {KekId} is not configured.", exception.KekId);
            return TenantSecretCommandSupport.Fail<TenantSecretWriteResult>(
                503, TenantSecretErrorCodes.KeyUnavailable, "The key-encryption key is not configured.");
        }
        catch (Exception exception) when (exception is TenantSecretAuditUnavailableException or PlatformTransactionUnavailableException)
        {
            _logger.LogError(exception, "Tenant secret write could not be recorded; nothing was written.");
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

    private async Task<TenantSecretOutcome<TenantSecretWriteResult>> WriteAsync(
        IPlatformTransactionSession session, WriteTenantSecretCommand command, CancellationToken cancellationToken)
    {
        var caller = command.Caller;
        var consumer = caller.Consumer;
        if (await _secrets.FindActiveByKeyAsync(
                session, caller.TenantId, consumer.ConsumerModule, command.LegalEntityId, command.ScopeRef, command.Name,
                cancellationToken) is not null)
        {
            const string message = "A live secret with this key already exists; rotate it instead.";
            return new TenantSecretOutcome<TenantSecretWriteResult>(
                TenantSecretCommandSupport.Fail<TenantSecretWriteResult>(409, TenantSecretErrorCodes.AlreadyExists, message),
                TenantSecretCommandSupport.Refusal(caller, TenantSecretAuditIntent.WriteRequestType, AuditOperation.Create, 409,
                    TenantSecretErrorCodes.AlreadyExists, null));
        }

        var now = TenantSecretCommandSupport.UtcNow(_timeProvider);
        var actor = caller.DelegatedUserId?.ToString("D") ?? string.Empty;
        var secret = new TenantSecret
        {
            TenantId = caller.TenantId,
            LegalEntityId = command.LegalEntityId,
            OwnerModule = consumer.ConsumerModule,
            ScopeRef = command.ScopeRef,
            Name = command.Name,
            State = TenantSecretState.Active,
            SecretVersion = 1,
            SetAt = now,
            SetBy = actor,
            SetByService = consumer.ServiceName,
            ExpiresAt = command.ExpiresAt,
            CreatedDate = now,
            ModifiedDate = now,
            CreatedBy = actor,
            ModifiedBy = actor,
            Version = 1
        };
        secret.Cipher = _cipher.Seal(SealContext(secret), command.Value);

        var mac = _cipher.ComputeValueMac(caller.TenantId, null, command.Value);
        var result = new TenantSecretWriteResult(secret.Id, secret.SecretVersion, secret.SetAt, secret.ExpiresAt);
        await _secrets.InsertAsync(session, secret, cancellationToken);
        await _secrets.InsertRequestAsync(
            session,
            TenantSecretCommandSupport.Request(caller, command.IdempotencyKey, Operation, mac.KekId, Fingerprint(command, mac.MacHex), 201, result, now),
            cancellationToken);

        bool recorded;
        try
        {
            recorded = await TenantSecretAuditIntent.EnqueueAsync(
                _auditWriter, session, TenantSecretAuditIntent.Written(secret, caller), cancellationToken);
        }
        catch (InvalidOperationException exception)
        {
            throw new TenantSecretAuditUnavailableException(exception);
        }

        if (!recorded)
        {
            throw new TenantSecretAuditUnavailableException(null);
        }

        return new TenantSecretOutcome<TenantSecretWriteResult>(Response<TenantSecretWriteResult>.Success(result, 201), null);
    }

    private Task<Response<TenantSecretWriteResult>?> ReplayAsync(WriteTenantSecretCommand command, CancellationToken cancellationToken) =>
        TenantSecretCommandSupport.TryReplayAsync<TenantSecretWriteResult>(
            _secrets,
            command.Caller,
            command.IdempotencyKey,
            Operation,
            kekId => Fingerprint(command, _cipher.ComputeValueMac(command.Caller.TenantId, kekId, command.Value).MacHex),
            cancellationToken);

    private static string Fingerprint(WriteTenantSecretCommand command, string valueMacHex) =>
        TenantSecretCommandSupport.Fingerprint(
            Operation,
            valueMacHex,
            command.LegalEntityId?.ToString("D"),
            command.ScopeRef,
            command.Name,
            TenantSecretCommandSupport.Iso(command.ExpiresAt));

    private async Task<Response<TenantSecretWriteResult>> RefuseAsync(
        TenantSecretCaller caller, int statusCode, string reasonCode, string message, CancellationToken cancellationToken)
    {
        await TenantSecretCommandSupport.RecordRefusalAsync(
            _refusalWriter,
            _transactions,
            _logger,
            TenantSecretCommandSupport.Refusal(caller, TenantSecretAuditIntent.WriteRequestType, AuditOperation.Create, statusCode, reasonCode, null),
            cancellationToken);
        return TenantSecretCommandSupport.Fail<TenantSecretWriteResult>(statusCode, reasonCode, message);
    }

    internal static TenantSecretSealContext SealContext(TenantSecret secret) =>
        new(secret.Id, secret.TenantId, secret.LegalEntityId, secret.OwnerModule, secret.ScopeRef, secret.Name, secret.SecretVersion);
}
