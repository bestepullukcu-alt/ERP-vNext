using Diten.HcmService.Application.Common;
using Diten.HcmService.Application.Common.Models;
using Diten.HcmService.Application.Common.Protection;
using Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Commands;
using Diten.HcmService.Domain.Entities;
using Diten.HcmService.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Diten.HcmService.Application.Features.CoreHrEmployeeMaster.Handlers.CommandHandlers;

/// <summary>
/// Reads and encrypts first, then writes all renewed records and one audit row in one transaction. A record that was written in
/// between is left alone, and so is one that holds a value that does not open. Neither its version nor its change time moves.
/// An error of the database that passes has a type of its own, because the job tries again and such an attempt is not recorded.
/// </summary>
public sealed class RenewEmployeeFieldProtectionHandler(
    IHcmUnitOfWork unitOfWork,
    IEmployeeProtectionRenewalRepository repository,
    IEmployeeProtectionKeyRing keyRing,
    IEmployeeFieldProtector protector,
    IHcmStoreErrors storeErrors,
    ILogger<RenewEmployeeFieldProtectionHandler> logger)
    : IRequestHandler<RenewEmployeeFieldProtectionCommand, Response<FieldProtectionRenewalResponse>>
{
    public async Task<Response<FieldProtectionRenewalResponse>> Handle(RenewEmployeeFieldProtectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        try
        {
            return await RenewAsync(request, cancellationToken);
        }
        catch (Exception exception) when (storeErrors.IsTransient(exception))
        {
            throw new HcmStoreUnavailableException(exception.GetType().Name);
        }
    }

    private async Task<Response<FieldProtectionRenewalResponse>> RenewAsync(RenewEmployeeFieldProtectionCommand request, CancellationToken cancellationToken)
    {
        var keys = new CurrentKeys(
            keyRing.Keys.CurrentEncryptionKeyVersion,
            await KeyCheckIdAsync(EmployeeProtectionKeyKind.Encryption, keyRing.Keys.CurrentEncryptionKeyVersion, cancellationToken),
            keyRing.Keys.CurrentDigestKeyVersion,
            await KeyCheckIdAsync(EmployeeProtectionKeyKind.Digest, keyRing.Keys.CurrentDigestKeyVersion, cancellationToken));

        var writes = new List<PreparedWrite>();
        var unreadable = new List<Guid>();
        foreach (var recordId in request.RecordIds)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var record = new EmployeeProtectedRecordReference(request.TenantId, recordId);
            try
            {
                if (await PrepareAsync(request.Collection, record, cancellationToken) is { } write)
                {
                    writes.Add(write);
                }
            }
            catch (EmployeeProtectedFieldUnreadableException exception)
            {
                unreadable.Add(recordId);
                logger.LogWarning(
                    "A record keeps its older key, because a value of it does not open. Record={RecordKind}/{RecordId} Field={Field} KeyVersion={KeyVersion} Error={ErrorKind}",
                    exception.RecordKind,
                    exception.RecordId,
                    exception.Field,
                    exception.KeyVersion,
                    exception.ErrorKind);
            }
        }

        RenewedBatch? batch = null;
        try
        {
            await unitOfWork.ExecuteAsync(
                async (transaction, token) =>
                {
                    batch = await WriteAsync(transaction, writes, keys, token);
                    return true;
                },
                cancellationToken);
        }
        catch (HcmCommitResultUnknownException exception) when (batch is not null)
        {
            // The audit library drops the row of a command that threw, also when it was stored. This line is then the only trace.
            logger.LogWarning(
                "It is not known whether a batch of the field protection renewal was stored. Collection={Collection} Records={Records} From={OlderVersions} To={Version} CorrelationId={CorrelationId} ErrorType={ErrorType}",
                request.Collection,
                batch.Records,
                batch.OlderVersions,
                batch.Version,
                request.CorrelationId,
                exception.CauseType);
            throw;
        }

        if (batch is not null)
        {
            logger.LogInformation(
                "Field protection renewed. Collection={Collection} Records={Records} From={OlderVersions} To={Version} CorrelationId={CorrelationId}",
                request.Collection,
                batch.Records,
                batch.OlderVersions,
                batch.Version,
                request.CorrelationId);
        }

        var renewed = batch?.Records ?? 0;
        return Response<FieldProtectionRenewalResponse>.Success(
            new FieldProtectionRenewalResponse(batch?.KeyCheckId, renewed, writes.Count - renewed, unreadable));
    }

    private async Task<Guid> KeyCheckIdAsync(EmployeeProtectionKeyKind kind, string version, CancellationToken cancellationToken)
        => await repository.FindKeyCheckIdAsync(kind, version, cancellationToken)
            ?? throw new InvalidOperationException($"The first use of the current key is not recorded ({kind}).");

    /// <summary>Stores the records that nobody wrote in the meantime; nothing when there was none.</summary>
    private static async Task<RenewedBatch?> WriteAsync(
        IHcmTransaction transaction,
        IReadOnlyList<PreparedWrite> writes,
        CurrentKeys keys,
        CancellationToken cancellationToken)
    {
        var stored = new List<PreparedWrite>();
        foreach (var write in writes)
        {
            if (await write.StoreAsync(cancellationToken))
            {
                stored.Add(write);
            }
        }

        if (stored.Count == 0)
        {
            transaction.DeclareNoChange();
            return null;
        }

        // One batch names one key: that of the encryption when it moved for any record, else that of the digests.
        var batch = stored.Any(write => write.OlderEncryptionVersion is not null)
            ? new RenewedBatch(stored.Count, keys.EncryptionCheckId, VersionsOf(write => write.OlderEncryptionVersion), keys.EncryptionVersion)
            : new RenewedBatch(stored.Count, keys.DigestCheckId, VersionsOf(write => write.OlderDigestVersion), keys.DigestVersion);
        await transaction.RecordAuditAsync(batch.KeyCheckId, cancellationToken);
        return batch;

        string VersionsOf(Func<PreparedWrite, string?> version)
            => string.Join(",", stored.Select(version).OfType<string>().Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));
    }

    /// <summary>
    /// Encrypts the values of one record again and returns the write that stores them; nothing when it holds none, or when
    /// somebody else moved it to the current keys already.
    /// </summary>
    private async Task<PreparedWrite?> PrepareAsync(
        EmployeeProtectedCollection collection,
        EmployeeProtectedRecordReference record,
        CancellationToken cancellationToken)
    {
        if (collection == EmployeeProtectedCollection.ChangeHistory)
        {
            var row = await repository.ReadHistoryAsync(record, cancellationToken);
            if (row is null)
            {
                return null;
            }

            var owner = EmployeeProtectedRecord.History(record.TenantId, record.RecordId);
            var changes = row.Changes.Select(change => Renew(owner, change, row.EncryptionKeyVersion)).ToArray();
            if (row.EncryptionKeyVersion is not { } version || version == protector.CurrentEncryptionKeyVersion)
            {
                // Without a version it holds no sensitive value, or one would not have opened.
                return null;
            }

            return new PreparedWrite(version, null, token => repository.ReplaceHistoryValuesAsync(row, changes, protector.CurrentEncryptionKeyVersion, token));
        }

        if (await repository.ReadFieldsAsync(collection, record, cancellationToken) is not { } fields)
        {
            return null;
        }

        var place = collection == EmployeeProtectedCollection.Employees
            ? EmployeeProtectedRecord.Employee(record.TenantId, record.RecordId)
            : EmployeeProtectedRecord.Draft(record.TenantId, record.RecordId);
        if (protector.Seal(place, protector.Open(place, fields)) is not { } renewed)
        {
            return null;
        }

        var older = (Encryption: OlderThan(fields.EncryptionKeyVersion, renewed.EncryptionKeyVersion), Digest: OlderThan(fields.DigestKeyVersion, renewed.DigestKeyVersion));
        return older is (null, null)
            ? null
            : new PreparedWrite(older.Encryption, older.Digest, token => repository.ReplaceFieldsAsync(collection, record, fields, renewed, token));
    }

    /// <summary>The version a value moves away from, "none" when it named none; nothing when it is the current one already.</summary>
    private static string? OlderThan(string? stored, string? current) => stored == current ? null : stored ?? "none";

    private EmployeeFieldChange Renew(EmployeeProtectedRecord row, EmployeeFieldChange change, string? version)
    {
        return !EmployeeSensitiveFieldNames.Contains(change.Field)
            ? change
            : new EmployeeFieldChange
            {
                Field = change.Field,
                OldValue = RenewValue(EmployeeHistorySlot.Old, change.OldValue),
                NewValue = RenewValue(EmployeeHistorySlot.New, change.NewValue)
            };

        string? RenewValue(EmployeeHistorySlot slot, string? value)
            => value is null
                ? null
                : protector.SealHistoryValue(row, change.Field, slot, protector.OpenHistoryValue(row, change.Field, slot, version, value));
    }

    private sealed record CurrentKeys(string EncryptionVersion, Guid EncryptionCheckId, string DigestVersion, Guid DigestCheckId);

    /// <summary>The versions one record moves away from; nothing for a key that does not change.</summary>
    private sealed record PreparedWrite(string? OlderEncryptionVersion, string? OlderDigestVersion, Func<CancellationToken, Task<bool>> StoreAsync);

    private sealed record RenewedBatch(int Records, Guid KeyCheckId, string OlderVersions, string Version);
}
