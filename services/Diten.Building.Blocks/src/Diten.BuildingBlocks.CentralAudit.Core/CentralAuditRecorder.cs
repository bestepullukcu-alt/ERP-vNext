using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using MongoDB.Driver.Core.Bindings;

namespace Diten.BuildingBlocks.CentralAudit;

/// <summary>
/// For a repository that owns a Mongo transaction: write the CURRENT marked command's central-audit event into that
/// transaction, so it commits with the business data or not at all (AUD-001 K2: record and data together). One line
/// inside the transaction callback:
/// <code>await _centralAudit.EnlistAsync(session, entityId, ct);</code>
/// No marked command in flight (a background job, an unmarked command) → no-op. Called again in a later transaction of
/// the same command → no-op (the row exists once).
/// </summary>
public interface ICentralAuditTransaction
{
    Task EnlistAsync(IClientSessionHandle session, Guid? entityId = null, CancellationToken ct = default);

    /// <summary>
    /// MOD-0021-FU03 DL-3 (G-d) — the same enlistment, with the NAMES of the fields this transaction changed (never values).
    /// The names are written into the row IN this transaction (they survive a crash after the commit). The entity type's
    /// catalog (<see cref="ICentralAuditFieldCatalog"/>) is checked first: a name outside it throws
    /// <see cref="ArgumentException"/> before anything is written, so the transaction — and its business write — does not
    /// commit. A later transaction of the same command adds its names to the same row (merged, unique, ordinal-sorted).
    /// </summary>
    Task EnlistAsync(IClientSessionHandle session, Guid? entityId, CentralAuditChangedFields changedFields, CancellationToken ct = default);

    /// <summary>
    /// MOD-0021-FU03 DL-2 (F-8, AC-39) — the explicit "nothing to write" of a regulated command's idempotent replay: called
    /// inside the transaction that found nothing to change. No row is written and the command succeeds. Accepted only with a
    /// session that has an OPEN transaction (<c>session.IsInTransaction</c>); otherwise the command does not succeed
    /// (<see cref="CentralAuditNotEnlistedException"/>, nothing written). <see cref="EnlistAsync"/> in the same command →
    /// it does not succeed (<c>CentralAuditDeclarationInvalid</c>). No marked command in flight → no-op. For a declaration
    /// without <see cref="ICentralAuditRegulated"/> it changes nothing.
    /// </summary>
    void DeclareNoChange(IClientSessionHandle session);
}

/// <summary>
/// The same enlistment without a constructor dependency — one added line in a repository's transaction callback:
/// <code>await CentralAuditTransaction.EnlistAsync(s, ct: ct);</code>
/// It reaches the recorder of the marked command that is running on this async flow (set by
/// <see cref="CentralAuditBehavior{TRequest,TResponse}"/>); with none — a sweeper, an unmarked command, a host without
/// <c>AddCentralAudit</c>, a unit test that builds the repository by hand — it does nothing.
/// </summary>
public static class CentralAuditTransaction
{
    public static Task EnlistAsync(IClientSessionHandle session, Guid? entityId = null, CancellationToken ct = default) =>
        CentralAuditRecorder.Ambient.Value is { } recorder
            ? recorder.EnlistAsync(session, entityId, ct)
            : Task.CompletedTask;

    /// <summary>The same as <see cref="ICentralAuditTransaction.EnlistAsync(IClientSessionHandle, Guid?, CentralAuditChangedFields, CancellationToken)"/>, through the ambient recorder (none → no-op).</summary>
    public static Task EnlistAsync(IClientSessionHandle session, Guid? entityId, CentralAuditChangedFields changedFields, CancellationToken ct = default) =>
        CentralAuditRecorder.Ambient.Value is { } recorder
            ? recorder.EnlistAsync(session, entityId, changedFields, ct)
            : Task.CompletedTask;

    /// <summary>The same as <see cref="ICentralAuditTransaction.DeclareNoChange"/>, through the ambient recorder (none → no-op).</summary>
    public static void DeclareNoChange(IClientSessionHandle session) => CentralAuditRecorder.Ambient.Value?.DeclareNoChange(session);
}

/// <summary>
/// Request-scoped: the events of the marked commands in flight (a stack — a handler may send another marked command).
/// <see cref="CentralAuditBehavior{TRequest,TResponse}"/> opens and closes them; a repository enlists the innermost one
/// in its transaction.
///
/// <para>THE THREE ENDINGS.</para>
/// <list type="bullet">
/// <item>Enlisted, and the command succeeded → the row committed with the first business transaction as
/// <see cref="CentralAuditOutboxStatus.AwaitingCommand"/>; it is confirmed deliverable now.</item>
/// <item>Enlisted, and the command failed → if its transaction aborted the row is gone with it. If a transaction of the
/// command had committed (it can commit without business data — "not found" answered inside it — or before a later step
/// of a multi-transaction command fails), the row is kept as <see cref="CentralAuditOutboxStatus.Abandoned"/> and never
/// delivered: a failed command has no central record. Its partial writes stay visible in the module's own history.</item>
/// <item>Not enlisted (the command owns no transaction) → succeeded: the row is written right after the command
/// (⚠ the gap: a crash between the command and this write loses the record — logged, counted in the evidence);
/// failed: nothing.</item>
/// </list>
/// </summary>
public sealed class CentralAuditRecorder : ICentralAuditTransaction
{
    /// <summary>The recorder of the marked command running on this async flow (see <see cref="CentralAuditTransaction"/>).</summary>
    internal static readonly AsyncLocal<CentralAuditRecorder?> Ambient = new();

    private readonly Stack<PendingCentralAuditEvent> _inFlight = new();
    private readonly ICentralAuditOutboxStore _store;
    private readonly ICentralAuditScope _scope;
    private readonly CentralAuditSource _source;
    private readonly TimeProvider _clock;
    private readonly bool _requireEnlistment;
    private readonly ILogger<CentralAuditRecorder> _logger;
    private readonly IReadOnlyList<ICentralAuditFieldCatalog> _fieldCatalogs;

    public CentralAuditRecorder(
        ICentralAuditOutboxStore store,
        ICentralAuditScope scope,
        CentralAuditSource source,
        TimeProvider clock,
        Microsoft.Extensions.Options.IOptions<CentralAuditOptions> options,
        ILogger<CentralAuditRecorder> logger,
        IEnumerable<ICentralAuditFieldCatalog> fieldCatalogs)
    {
        _store = store;
        _scope = scope;
        _source = source;
        _clock = clock;
        _requireEnlistment = options.Value.RequireEnlistment;
        _logger = logger;
        _fieldCatalogs = fieldCatalogs.ToList();
    }

    /// <summary>Opens the event when the marked command starts — the scope is read NOW, from the caller's resolved context.</summary>
    internal PendingCentralAuditEvent? Begin(ICentralAuditDeclaration declaration, string requestType)
    {
        if (!_scope.IsResolved)
        {
            // No tenant, no record: Platform files every event under a tenant. Loud, never silent (AUD-001 §4.3).
            _logger.LogError(
                "Central audit: {RequestType} ran without a resolved caller scope; no central record can be filed for it.",
                requestType);
            return null;
        }

        var now = _clock.GetUtcNow().UtcDateTime;
        var eventId = Guid.NewGuid();
        var metadata = declaration.CentralAudit;
        var record = new CentralAuditOutboxRecord
        {
            Id = eventId,
            TenantId = _scope.TenantId,
            CompanyId = _scope.CompanyId,
            ActorId = _scope.ActorId,
            ActorDisplayName = _scope.ActorDisplayName,
            ActorType = _scope.ActorType,
            SourceService = _source.Service,
            SourceModule = metadata.SourceModule,
            Category = metadata.Category,
            Operation = metadata.Operation,
            EntityType = metadata.EntityType,
            RequestType = requestType,
            CorrelationId = _scope.CorrelationId == Guid.Empty ? eventId : _scope.CorrelationId,
            OccurredAtUtc = now,

            NextAttemptAtUtc = now,
            CreatedAtUtc = now
        };
        record.Status = CentralAuditOutboxStatus.Pending;

        var pending = new PendingCentralAuditEvent(record, declaration is ICentralAuditOutsideTransaction, declaration is ICentralAuditRegulated);
        _inFlight.Push(pending);
        return pending;
    }

    public Task EnlistAsync(IClientSessionHandle session, Guid? entityId = null, CancellationToken ct = default) =>
        EnlistCoreAsync(session, entityId, changedFields: null, ct);

    public Task EnlistAsync(IClientSessionHandle session, Guid? entityId, CentralAuditChangedFields changedFields, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(changedFields);
        return EnlistCoreAsync(session, entityId, changedFields, ct);
    }

    private async Task EnlistCoreAsync(IClientSessionHandle session, Guid? entityId, CentralAuditChangedFields? changedFields, CancellationToken ct)
    {
        if (_inFlight.Count == 0)
        {
            return;
        }

        var pending = _inFlight.Peek();
        var names = changedFields is { Names.Count: > 0 } ? changedFields : null;
        if (names is not null)
        {
            // DL-3 (AC-11): before anything is written — the throw aborts the caller's transaction and its business write.
            EnsureCatalogued(pending, names);
        }

        var row = pending.Snapshot(entityId);
        // DL-3 (AC-12): the names are written IN the transaction, with the row — never later by a separate update.
        row.ChangedFields = names?.ToRowList();
        row.WrittenInCommandTransaction = true;
        row.Status = row.IsV2() ? CentralAuditOutboxStatus.AwaitingCommandV2 : CentralAuditOutboxStatus.AwaitingCommand;
        // Never swallowed (AC-39): a row that cannot be written fails the transaction, so the business write does not commit
        // without its record.
        await _store.InsertInTransactionAsync(session, row, ct);

        // Recorded per transaction attempt: WithTransactionAsync re-runs the callback after a transient conflict, and an
        // attempt that aborted took its row (and its names) with it — only a committed attempt counts (DL-2 low finding).
        pending.MarkEnlisted(AttemptOf(session));
        pending.Record.EntityId ??= entityId;
    }

    /// <summary>
    /// DL-3 — every name is in the catalog of the event's entity type (the union of the service's catalogs; none registered =
    /// empty = every name refused). <see cref="ArgumentException"/> naming the request type only.
    /// </summary>
    internal void EnsureCatalogued(PendingCentralAuditEvent pending, CentralAuditChangedFields changedFields)
    {
        var permitted = new HashSet<string>(StringComparer.Ordinal);
        foreach (var catalog in _fieldCatalogs)
        {
            if (catalog.ChangedFields?.TryGetValue(pending.Record.EntityType, out var names) == true && names is not null)
            {
                permitted.UnionWith(names);
            }
        }

        changedFields.EnsureCatalogued(permitted, pending.Record.RequestType);
    }

    /// <summary>
    /// The transaction attempt a call belongs to (the driver starts a new one for every retry and marks an aborted one
    /// <see cref="CoreTransactionState.Aborted"/>). Null when the session has no open transaction, or when it is a test double
    /// that cannot report one — counted as today (the attempt is not known to have aborted).
    /// </summary>
    private static CoreTransaction? AttemptOf(IClientSessionHandle session)
    {
        try
        {
            return session.IsInTransaction ? session.WrappedCoreSession?.CurrentTransaction : null;
        }
        catch (NotSupportedException)
        {
            return null;
        }
    }

    /// <summary>
    /// DL-2 — the declaration's catalogued event name (checked by the runner before the body): the row becomes a V2 row and
    /// waits as <see cref="CentralAuditOutboxStatus.PendingV2"/>, which an earlier version's dispatcher never reads.
    /// </summary>
    internal static void Name(PendingCentralAuditEvent pending, string eventName)
    {
        pending.Record.EventName = eventName;
        pending.Record.Status = CentralAuditOutboxStatus.PendingV2;
    }

    public void DeclareNoChange(IClientSessionHandle session)
    {
        ArgumentNullException.ThrowIfNull(session);
        if (_inFlight.Count == 0)
        {
            return;
        }

        var pending = _inFlight.Peek();
        pending.MarkNoChange(AttemptOf(session));
        // Read NOW: once the callback returns the transaction is over. Without an open transaction the "no change" is not
        // tied to anything the command wrote — refused by the runner (not-enlisted, nothing written).
        if (!session.IsInTransaction)
        {
            pending.NoChangeOutsideTransaction = true;
        }
    }

    /// <summary>
    /// MOD-0021-FU03 DL-2 — the refusal row of a regulated command: written AFTER the command's transaction ended, outside any
    /// transaction, with a NEW event id and the V2 status (an earlier version never sends it as a success). The reason is
    /// already the recordable code. A write that fails does not change the command's result (logged, like today).
    /// </summary>
    internal Task RecordRefusalAsync(PendingCentralAuditEvent pending, string outcome, string reasonCode)
    {
        var now = _clock.GetUtcNow().UtcDateTime;
        var row = pending.Record.Copy();
        row.Id = Guid.NewGuid();
        row.Outcome = outcome;
        row.FailureReason = reasonCode;
        // DL-3: a refusal row carries no changed-field names (CT decision 1: the not-enlisted row's ChangedFields is null).
        row.ChangedFields = null;
        row.WrittenInCommandTransaction = false;
        row.ConfirmedByCommand = true;
        row.Status = CentralAuditOutboxStatus.PendingV2;
        row.Attempts = 0;
        row.LastError = null;
        row.DeliveredAtUtc = null;
        row.NextAttemptAtUtc = now;
        row.CreatedAtUtc = now;
        return TryAsync(() => _store.InsertAsync(row, CancellationToken.None), row, "refusal row");
    }

    /// <summary>The command succeeded.</summary>
    internal Task CompleteAsync(PendingCentralAuditEvent pending, Guid? entityId, CancellationToken ct) =>
        CompleteAsync(pending, entityId, changedFields: null, ct);

    /// <summary>
    /// The command succeeded; DL-3 <paramref name="changedFields"/> are the names its ending carries (already checked against
    /// the catalog by the runner). They are written only on the outside-transaction row: an enlisted command names its fields
    /// in its transaction.
    /// </summary>
    internal async Task CompleteAsync(PendingCentralAuditEvent pending, Guid? entityId, CentralAuditChangedFields? changedFields, CancellationToken ct)
    {
        Pop(pending);
        var record = pending.Record;

        if (pending.Enlisted)
        {
            if (changedFields is { Names.Count: > 0 })
            {
                // Never a separate update after the commit (AC-12): the names of an enlisted command go through EnlistAsync.
                _logger.LogError(
                    "Central audit: {RequestType} enlisted its event and also named changed fields on its ending; ending names are not recorded for an enlisted event (name them in EnlistAsync). EventId={EventId}",
                    record.RequestType,
                    record.Id);
            }

            // Entity id first: the row is not deliverable until it is confirmed, so the dispatcher never sends it without one.
            if (entityId is { } late)
            {
                await TryAsync(() => _store.SetEntityIdIfMissingAsync(record.Id, late, CancellationToken.None), record, "entity id");
            }

            await TryAsync(() => _store.ConfirmAsync(record.Id, CancellationToken.None), record, "confirmation");
            return;
        }

        if (_requireEnlistment && !pending.OutsideTransaction)
        {
            // Every write of this service enlists; a success that enlisted nothing wrote nothing (idempotent replay, no-op).
            _logger.LogInformation(
                "Central audit: {RequestType} succeeded without writing (no transaction enlisted the event); no central record. TenantId={TenantId} EventId={EventId}",
                record.RequestType,
                record.TenantId,
                record.Id);
            return;
        }

        record.EntityId = entityId ?? record.EntityId;
        if (changedFields is { Names.Count: > 0 })
        {
            // DL-3: a row with names is a V2 row (an earlier version never sends it without them).
            record.ChangedFields = changedFields.ToRowList();
            record.Status = CentralAuditOutboxStatus.PendingV2;
        }

        // ⚠ THE GAP, BY NAME: the command's data is already written. If this insert fails (or the process dies between the
        // command and this line) the event is lost and only this error line says so. A command that owns a Mongo
        // transaction closes the gap with EnlistAsync. CancellationToken.None: a client that hung up does not cancel the record.
        await TryAsync(() => _store.InsertAsync(record, CancellationToken.None), record, "outbox row");
    }

    /// <summary>The command failed (threw, or answered a failed envelope).</summary>
    internal async Task AbandonAsync(PendingCentralAuditEvent pending)
    {
        Pop(pending);
        if (pending.Enlisted)
        {
            // Matches nothing when the enlisting transaction aborted; otherwise the committed row is kept, never delivered.
            await TryAsync(() => _store.AbandonAsync(pending.Record.Id, CancellationToken.None), pending.Record, "abandonment");
        }
    }

    private void Pop(PendingCentralAuditEvent pending)
    {
        if (_inFlight.Count > 0 && ReferenceEquals(_inFlight.Peek(), pending))
        {
            _inFlight.Pop();
        }
    }

    private async Task TryAsync(Func<Task> write, CentralAuditOutboxRecord record, string what)
    {
        try
        {
            await write();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Central audit: the {What} could not be written after the command ended. TenantId={TenantId} EventId={EventId} RequestType={RequestType} EntityType={EntityType}",
                what,
                record.TenantId,
                record.Id,
                record.RequestType,
                record.EntityType);
        }
    }
}

internal sealed class PendingCentralAuditEvent(CentralAuditOutboxRecord record, bool outsideTransaction, bool regulated = false)
{
    public CentralAuditOutboxRecord Record { get; } = record;

    public bool OutsideTransaction { get; } = outsideTransaction;

    /// <summary>The declaration carries <see cref="ICentralAuditRegulated"/> (DL-2).</summary>
    public bool Regulated { get; } = regulated;

    private readonly List<CoreTransaction?> _enlistedIn = [];
    private readonly List<CoreTransaction?> _noChangeIn = [];

    /// <summary>
    /// The event was enlisted in a transaction attempt that did not abort. An attempt WithTransactionAsync aborted and re-ran
    /// (TransientTransactionError) leaves no flag behind: its row went with it (DL-2 low finding, closed in DL-3).
    /// </summary>
    public bool Enlisted => _enlistedIn.Exists(Counts);

    /// <summary><see cref="ICentralAuditTransaction.DeclareNoChange"/> was called for this event (DL-2), in an attempt that did not abort.</summary>
    public bool NoChangeDeclared => _noChangeIn.Exists(Counts);

    public void MarkEnlisted(CoreTransaction? attempt) => _enlistedIn.Add(attempt);

    public void MarkNoChange(CoreTransaction? attempt) => _noChangeIn.Add(attempt);

    private static bool Counts(CoreTransaction? attempt) => attempt is null || attempt.State != CoreTransactionState.Aborted;

    /// <summary>...with a session that had no open transaction (refused by the runner).</summary>
    public bool NoChangeOutsideTransaction { get; set; }

    /// <summary>A copy for one transaction attempt — the in-memory record is never the object a driver serialized and tracked.</summary>
    public CentralAuditOutboxRecord Snapshot(Guid? entityId)
    {
        var copy = Record.Copy();
        copy.EntityId ??= entityId;
        return copy;
    }
}

/// <summary>The service this package files events for (Platform <c>SourceService</c>).</summary>
public sealed record CentralAuditSource(string Service);
