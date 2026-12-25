using System.Runtime.ExceptionServices;
using Microsoft.Extensions.Logging;

namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// MOD-0021-FU03 DL-1 — the request-scoped <see cref="ICentralAuditCommandRunner"/> over the command's
/// <see cref="CentralAuditRecorder"/>. Registered by <c>AddCentralAuditCore</c> (and so by <c>AddCentralAudit</c>).
///
/// <para>DL-2 (G-c, F-8) — the same code for the MediatR and the MediatR-less path:</para>
/// <list type="bullet">
/// <item>Before the body (scope resolved): a regulated declaration (<see cref="ICentralAuditRegulated"/>) with an unknown
/// category / operation name → <c>CentralAuditDeclarationUnknown</c>; regulated + <see cref="ICentralAuditOutsideTransaction"/>
/// → <c>CentralAuditDeclarationInvalid</c>; an <see cref="ICentralAuditEventName"/> outside the service catalog → refused
/// (<see cref="CentralAuditEventCatalogGuard"/>).</item>
/// <item>A regulated command that fails (throws, or <c>classify</c> says not succeeded) → its event is abandoned FIRST, then
/// the declaration's <see cref="ICentralAuditRegulated.ClassifyFailure"/> decides: Failed / Denied → a separate refusal row
/// outside the aborted transaction; NotRecorded → nothing.</item>
/// <item>A regulated command that succeeds without enlisting → <see cref="CentralAuditNotEnlistedException"/> (+ a Failed /
/// not-enlisted row); "no change" declared without an open transaction → the same exception, no row; no change declared AND
/// enlisted → <c>CentralAuditDeclarationInvalid</c> (+ a Failed / not-enlisted row outside the transaction: DL-3, CT decision 1).</item>
/// <item><c>classify</c> or <c>ClassifyFailure</c> throwing abandons the event and the exception reaches the caller unchanged —
/// except when the body itself threw: then the BODY's exception reaches the caller unchanged and the classifier's is only logged
/// (its type, never its message; DL-2 low finding, closed in DL-3).</item>
/// <item>DL-3 — changed-field names on the ending (<see cref="CentralAuditEnding.ChangedFields"/>, the outside-transaction path)
/// are checked against the entity type's catalog before the row is written; a name outside it fails the command
/// (<see cref="ArgumentException"/>), no record.</item>
/// </list>
/// Refusal messages carry the fixed code and the request type only — no tenant, no id, no value.
/// </summary>
public sealed class CentralAuditCommandRunner : ICentralAuditCommandRunner
{
    /// <summary>Package code: a regulated declaration names a category / operation Platform does not know.</summary>
    public const string DeclarationUnknown = "CentralAuditDeclarationUnknown";

    /// <summary>Package code: a declaration (or its use) that cannot be honoured — regulated + outside the transaction, or no change + enlisted.</summary>
    public const string DeclarationInvalid = "CentralAuditDeclarationInvalid";

    private readonly CentralAuditRecorder _recorder;
    private readonly CentralAuditEventCatalogGuard _catalog;
    private readonly ILogger<CentralAuditCommandRunner> _logger;

    public CentralAuditCommandRunner(
        CentralAuditRecorder recorder,
        CentralAuditEventCatalogGuard catalog,
        ILogger<CentralAuditCommandRunner> logger)
    {
        _recorder = recorder;
        _catalog = catalog;
        _logger = logger;
    }

    public async Task<T> RunAsync<T>(
        ICentralAuditDeclaration declaration,
        string requestType,
        Func<CancellationToken, Task<T>> body,
        Func<T, CentralAuditEnding> classify,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestType);
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(classify);

        var pending = _recorder.Begin(declaration, requestType);
        if (pending is null)
        {
            // No resolved scope: unchanged (the recorder logged it; the pack's open question to the owner).
            return await body(cancellationToken);
        }

        try
        {
            RefuseBeforeTheBody(declaration, requestType, pending);
        }
        catch
        {
            await _recorder.AbandonAsync(pending);
            throw;
        }

        T result = default!;
        ExceptionDispatchInfo? failure = null;
        var outer = CentralAuditRecorder.Ambient.Value;
        CentralAuditRecorder.Ambient.Value = _recorder;
        try
        {
            result = await body(cancellationToken);
        }
        catch (Exception exception)
        {
            failure = ExceptionDispatchInfo.Capture(exception);
        }
        finally
        {
            CentralAuditRecorder.Ambient.Value = outer;
        }

        // Completion and abandonment run AFTER the ambient event is restored: nothing they do can enlist again.
        if (failure is not null)
        {
            await _recorder.AbandonAsync(pending);
            try
            {
                await RecordFailureAsync(declaration, pending, response: null, failure.SourceException);
            }
            catch (Exception classifierFailure)
            {
                // The body's exception is the command's result: a classifier that throws must not replace it. Its type only —
                // never its message (it may carry what the classifier read).
                _logger.LogError(
                    "Central audit: ClassifyFailure of {RequestType} threw {ExceptionType} while classifying the body's exception; no refusal row, the body's exception reaches the caller. EventId={EventId}",
                    requestType,
                    classifierFailure.GetType().Name,
                    pending.Record.Id);
            }

            failure.Throw();
        }

        CentralAuditEnding ending;
        try
        {
            ending = classify(result);
        }
        catch
        {
            // A classifier that throws must not leave the event open on the recorder's stack.
            await _recorder.AbandonAsync(pending);
            throw;
        }

        if (ending is not { IsSucceeded: true })
        {
            await _recorder.AbandonAsync(pending);
            await RecordFailureAsync(declaration, pending, result, exception: null);
            return result;
        }

        if (pending.Regulated)
        {
            await EnsureEnlistedAsync(pending, requestType);
            if (!pending.Enlisted)
            {
                // Declared "no change" inside an open transaction: nothing to record, the command succeeds.
                await _recorder.AbandonAsync(pending);
                return result;
            }
        }

        // DL-3 — AFTER the enlistment checks (their not-enlisted / CT decision 1 rows are never skipped), and only on the
        // outside-transaction path: an enlisted event's committed row is never abandoned for its ending's names (they are not
        // recorded for it; the recorder logs an error).
        if (!pending.Enlisted && ending.ChangedFields is { Names.Count: > 0 } endingNames)
        {
            try
            {
                _recorder.EnsureCatalogued(pending, endingNames);
            }
            catch
            {
                await _recorder.AbandonAsync(pending);
                throw;
            }
        }

        await _recorder.CompleteAsync(pending, ending.EntityId, ending.ChangedFields, cancellationToken);
        return result;
    }

    private void RefuseBeforeTheBody(ICentralAuditDeclaration declaration, string requestType, PendingCentralAuditEvent pending)
    {
        if (declaration is ICentralAuditRegulated)
        {
            if (!CentralAuditPlatformValues.IsKnown(declaration.CentralAudit))
            {
                throw new InvalidOperationException($"{DeclarationUnknown}: {requestType}");
            }

            if (declaration is ICentralAuditOutsideTransaction)
            {
                throw new InvalidOperationException($"{DeclarationInvalid}: {requestType}");
            }
        }

        if (declaration is ICentralAuditEventName named)
        {
            CentralAuditRecorder.Name(pending, _catalog.EnsureEventName(named.CentralAuditEventName, requestType));
        }
    }

    /// <summary>F-8: a regulated success is returned only when its event is enlisted, or "no change" was declared in a transaction.</summary>
    private async Task EnsureEnlistedAsync(PendingCentralAuditEvent pending, string requestType)
    {
        if (pending.Enlisted && pending.NoChangeDeclared)
        {
            await _recorder.AbandonAsync(pending);
            // DL-3, CT decision 1 (ct-karar-01): the enlisted transaction may have committed business data — a Failed row,
            // outside any transaction, new event id, V2 status, the library's reason code (catalog-exempt), no names.
            await _recorder.RecordRefusalAsync(
                pending,
                CentralAuditFailureClass.FailedOutcome,
                _catalog.RecordableReason(CentralAuditNotEnlistedException.Code));
            _logger.LogError(
                "Central audit: {RequestType} both declared no change and enlisted its event; its success is not returned ({Code}). EventId={EventId}",
                requestType,
                DeclarationInvalid,
                pending.Record.Id);
            throw new InvalidOperationException($"{DeclarationInvalid}: {requestType}");
        }

        if (pending.NoChangeOutsideTransaction)
        {
            await _recorder.AbandonAsync(pending);
            _logger.LogError(
                "Central audit: {RequestType} declared no change without an open Mongo transaction; its success is not returned ({Code}). EventId={EventId}",
                requestType,
                CentralAuditNotEnlistedException.Code,
                pending.Record.Id);
            throw new CentralAuditNotEnlistedException(requestType);
        }

        if (!pending.Enlisted && !pending.NoChangeDeclared)
        {
            await _recorder.AbandonAsync(pending);
            await _recorder.RecordRefusalAsync(
                pending,
                CentralAuditFailureClass.FailedOutcome,
                _catalog.RecordableReason(CentralAuditNotEnlistedException.Code));
            _logger.LogError(
                "Central audit: {RequestType} succeeded without enlisting its event in a Mongo transaction; its success is not returned ({Code}). EventId={EventId}",
                requestType,
                CentralAuditNotEnlistedException.Code,
                pending.Record.Id);
            throw new CentralAuditNotEnlistedException(requestType);
        }
    }

    /// <summary>
    /// A regulated command's failure, AFTER its event was abandoned (its transaction is over): the declaration classifies it;
    /// only the recordable reason code reaches the row — never the response, the exception's message or its stack.
    /// </summary>
    private async Task RecordFailureAsync(ICentralAuditDeclaration declaration, PendingCentralAuditEvent pending, object? response, Exception? exception)
    {
        if (declaration is not ICentralAuditRegulated regulated)
        {
            return;
        }

        var failureClass = regulated.ClassifyFailure(response, exception);
        if (failureClass is not { IsRecorded: true, Outcome: { } outcome })
        {
            return;
        }

        await _recorder.RecordRefusalAsync(pending, outcome, _catalog.RecordableReason(failureClass.ReasonCode));
    }
}
