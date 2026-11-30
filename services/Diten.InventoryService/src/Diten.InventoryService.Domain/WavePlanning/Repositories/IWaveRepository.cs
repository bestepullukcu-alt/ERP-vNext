using Diten.InventoryService.Domain.WavePlanning.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;
using Diten.InventoryService.Domain.WavePlanning.Rules;

namespace Diten.InventoryService.Domain.WavePlanning.Repositories;

public sealed record WaveQuery(Guid WarehouseId, IReadOnlyCollection<WaveStatus> Statuses, WaveType? WaveType, string? Search, DateTimeOffset? CutoffFrom,
    DateTimeOffset? CutoffTo, int Page, int PageSize);

public sealed record WavePage(IReadOnlyList<Wave> Items, long Total);

public sealed record WaveOrderPage(IReadOnlyList<WaveOrder> Items, long Total);

public sealed record WaveEventPage(IReadOnlyList<WaveEvent> Items, long Total);

/// <summary>What a write transaction did: how many records it changed and the entity the central record names.</summary>
public sealed record WaveWriteOutcome(int Affected, Guid? EntityId);

/// <summary>DL-3 — the exception queue's list (pack §3 <c>GetWaveExceptionListQuery</c>): a warehouse's rows, newest detection first.</summary>
public sealed record WaveExceptionQuery(Guid WarehouseId, IReadOnlyCollection<WaveExceptionStatus> Statuses, IReadOnlyCollection<WaveExceptionKind> Kinds,
    Guid? WaveId, int Page, int PageSize);

public sealed record WaveExceptionPage(IReadOnlyList<WaveException> Items, long Total);

/// <summary>The unique indexes a MOD-0180 write can hit (pack §4.6).</summary>
public enum WaveUniqueIndex
{
    /// <summary><c>(TenantId, Number)</c>.</summary>
    Number,

    /// <summary><c>(TenantId, LegalEntityId, CreatedBy, IdempotencyKey)</c>.</summary>
    CreateKey,

    /// <summary>The partial unique index on an ACTIVE membership (D-8): the outbound is in another active wave.</summary>
    ActiveOrder,

    /// <summary>An index of <c>wms_wave_events</c> (stream + seq, or a key event).</summary>
    Event,

    /// <summary><c>(TenantId, LegalEntityId, WarehouseId)</c> of <c>wms_wave_settings</c>.</summary>
    Settings,

    /// <summary>DL-3: the detection key of the exception queue (pack §4.4).</summary>
    Exception
}

public sealed class WaveDuplicateException(WaveUniqueIndex index, Exception? inner = null) : Exception($"Duplicate on {index}.", inner)
{
    public WaveUniqueIndex Index { get; } = index;
}

/// <summary>
/// A membership a command read as Planned was changed before the command's own write closed it (pack §8.12; CT decision 9: a close is
/// conditional on the state AND the version read) — the transaction is abandoned and the command answers its conflict / replay.
/// </summary>
public sealed class WaveMembershipChangedException() : Exception("A wave membership changed inside the write that closes it.");

/// <summary>
/// The membership write found the warehouse no longer wave managed inside its own transaction (pack §8.2 rule 1, §8.19 "Sıralama") — the
/// transaction is abandoned, nothing is written (422 <c>WAVE_SETTINGS_REQUIRED</c>).
/// </summary>
public sealed class WaveGateClosedException() : Exception("The warehouse is not wave managed.");

/// <summary>
/// MOD-0180 waves, memberships, timeline and warehouse settings (pack §3, §4). Every member is bound to the caller's resolved Tenant +
/// LegalEntity — another company's or tenant's wave does not exist here (404). Changes go through <see cref="InTransactionAsync"/>.
/// </summary>
public interface IWaveRepository
{
    Task<Wave?> FindAsync(Guid waveId, CancellationToken cancellationToken = default);

    Task<Wave?> FindByCreateKeyAsync(Guid createdBy, string idempotencyKey, CancellationToken cancellationToken = default);

    Task<WavePage> ListAsync(WaveQuery query, CancellationToken cancellationToken = default);

    /// <summary>The totals of the ACTIVE memberships of each wave (a wave without one is absent).</summary>
    Task<IReadOnlyDictionary<Guid, WaveTotals>> TotalsAsync(IReadOnlyCollection<Guid> waveIds, CancellationToken cancellationToken = default);

    Task<WaveOrderPage> OrdersAsync(Guid waveId, IReadOnlyCollection<WaveOrderState> states, int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>The ACTIVE memberships of one wave.</summary>
    Task<IReadOnlyList<WaveOrder>> ActiveOrdersAsync(Guid waveId, CancellationToken cancellationToken = default);

    /// <summary>Every membership of one wave that is in one of <paramref name="states"/>.</summary>
    Task<IReadOnlyList<WaveOrder>> OrdersInStatesAsync(Guid waveId, IReadOnlyCollection<WaveOrderState> states, CancellationToken cancellationToken = default);

    /// <summary>Every membership (any state, newest first) the named outbounds have or had in ONE wave.</summary>
    Task<IReadOnlyList<WaveOrder>> MembershipsAsync(Guid waveId, IReadOnlyCollection<Guid> outboundIds, CancellationToken cancellationToken = default);

    /// <summary>The ACTIVE memberships (in any wave of the company) of the outbounds named.</summary>
    Task<IReadOnlyList<WaveOrder>> ActiveMembershipsAsync(IReadOnlyCollection<Guid> outboundIds, CancellationToken cancellationToken = default);

    /// <summary>The outbounds of one warehouse that are in an active wave — what the candidate list leaves out.</summary>
    Task<IReadOnlyList<Guid>> ActiveOutboundIdsAsync(Guid warehouseId, CancellationToken cancellationToken = default);

    /// <summary>How many active memberships of the warehouse sit in a wave that is <see cref="WaveStatus.Releasing"/>.</summary>
    Task<long> ReleasingOrderCountAsync(Guid warehouseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// The outbounds of the warehouse whose ACTIVE membership sits in a <see cref="WaveStatus.Releasing"/> wave — the release (or its
    /// recovery) opens them with their wave, so a pending-order round skips them (pack §8.19 "Etkilenmeyenler").
    /// </summary>
    Task<IReadOnlyList<Guid>> ReleasingOutboundIdsAsync(Guid warehouseId, CancellationToken cancellationToken = default);

    /// <summary>The last <see cref="WaveEventKind.SettingsUpdated"/> row of a setting's stream (the switch the pending-order rounds refer to).</summary>
    Task<WaveEvent?> LastSettingsUpdateAsync(Guid settingsId, CancellationToken cancellationToken = default);

    Task<WaveEventPage> EventsAsync(Guid streamId, WaveEventStream stream, int page, int pageSize, CancellationToken cancellationToken = default);

    Task<WaveEvent?> FindKeyEventAsync(Guid streamId, Guid actorUserId, string requestOp, string idempotencyKey, CancellationToken cancellationToken = default);

    Task<WaveWarehouseSettings?> FindSettingsAsync(Guid warehouseId, CancellationToken cancellationToken = default);

    // ── DL-3: the exception queue ──

    Task<WaveException?> FindExceptionAsync(Guid exceptionId, CancellationToken cancellationToken = default);

    /// <summary>Every exception of the wave in ANY status (the detection reads the keys the queue already holds).</summary>
    Task<IReadOnlyList<WaveException>> WaveExceptionsAsync(Guid waveId, CancellationToken cancellationToken = default);

    Task<WaveExceptionPage> ExceptionsAsync(WaveExceptionQuery query, CancellationToken cancellationToken = default);

    Task<long> OpenExceptionCountAsync(Guid warehouseId, CancellationToken cancellationToken = default);

    /// <summary>The warehouse's waves in the given statuses (the dashboard's counts; a warehouse holds few open waves).</summary>
    Task<IReadOnlyList<Wave>> WavesInStatusesAsync(Guid warehouseId, IReadOnlyCollection<WaveStatus> statuses, DateTimeOffset? completedSince = null,
        CancellationToken cancellationToken = default);

    Task<long> ReleasedCountAsync(Guid warehouseId, DateTimeOffset from, DateTimeOffset to, CancellationToken cancellationToken = default);

    /// <summary>
    /// DL-5 (pack §8.16): the released waves of the warehouse the KPI series of <paramref name="fromUtc"/>..<paramref name="toUtc"/> (end
    /// excluded) can read — released before the end and not completed before the start, or with their cutoff inside the range — optionally of
    /// one type. The pick plan and the recalls are not loaded.
    /// </summary>
    Task<IReadOnlyList<Wave>> KpiWavesAsync(Guid warehouseId, WaveType? waveType, DateTimeOffset fromUtc, DateTimeOffset toUtc,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Runs <paramref name="work"/> in ONE multi-document transaction; the central-audit event is enlisted only when the work changed a record
    /// (<see cref="WaveWriteOutcome.Affected"/> &gt; 0). A unique-index refusal surfaces as <see cref="WaveDuplicateException"/>.
    /// </summary>
    Task<WaveWriteOutcome> InTransactionAsync(Func<IWaveWriteSession, CancellationToken, Task<WaveWriteOutcome>> work, CancellationToken cancellationToken = default);
}

public interface IWaveWriteSession
{
    Task InsertWaveAsync(Wave wave, CancellationToken cancellationToken = default);

    /// <summary>Replaces the wave if its stored version is still <paramref name="expectedVersion"/>; false = 0 records (a concurrent write won).</summary>
    Task<bool> ReplaceWaveAsync(Wave wave, int expectedVersion, CancellationToken cancellationToken = default);

    Task InsertOrdersAsync(IReadOnlyList<WaveOrder> orders, CancellationToken cancellationToken = default);

    /// <summary>
    /// DL-2 (pack §8.6 step 4): the membership becomes <see cref="WaveOrderState.Issued"/> with the tasks MOD-0178's port opened — only if it is
    /// still <see cref="WaveOrderState.Planned"/> at <paramref name="expectedVersion"/>; false = 0 records.
    /// </summary>
    Task<bool> MarkOrderIssuedAsync(Guid orderId, int expectedVersion, IReadOnlyList<Guid> taskIds, IReadOnlyList<string> taskNumbers, DateTimeOffset at,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Closes ONE membership (<c>Active = false</c>, never a delete) from <paramref name="from"/> to <paramref name="to"/> — only if it is still
    /// in <paramref name="from"/> at <paramref name="expectedVersion"/> (pack §8.12: state AND version); false = 0 records. A system close
    /// passes no <paramref name="closedBy"/>.
    /// </summary>
    Task<bool> CloseOrderAsync(Guid orderId, int expectedVersion, WaveOrderState from, WaveOrderState to, string? reason, Guid? closedBy, DateTimeOffset at,
        CancellationToken cancellationToken = default);

    Task InsertEventsAsync(IReadOnlyList<WaveEvent> events, CancellationToken cancellationToken = default);

    /// <summary>DL-3 (D-13): notes on a CLOSED membership the wave its order was moved to. A display fact — the membership stays closed.</summary>
    Task MarkOrderMovedAsync(Guid orderId, Guid targetWaveId, DateTimeOffset at, CancellationToken cancellationToken = default);

    /// <summary>DL-3: opens exceptions. A detection key the queue already holds is a <see cref="WaveDuplicateException"/> (the transaction aborts).</summary>
    Task InsertExceptionsAsync(IReadOnlyList<WaveException> exceptions, CancellationToken cancellationToken = default);

    /// <summary>DL-3: closes an OPEN exception as Resolved / Ignored, conditional on its Version; false when it changed or is not Open.</summary>
    Task<bool> CloseExceptionAsync(Guid exceptionId, int expectedVersion, WaveExceptionStatus to, WaveExceptionResolution resolution,
        CancellationToken cancellationToken = default);

    Task InsertSettingsAsync(WaveWarehouseSettings settings, CancellationToken cancellationToken = default);

    /// <summary>
    /// Writes the USER members of the setting (managed flag, time zone, thresholds) with its version and event seq if the stored version is
    /// still <paramref name="expectedVersion"/>; false = 0 records. <see cref="WaveWarehouseSettings.GateSeq"/> is never written here.
    /// </summary>
    Task<bool> UpdateSettingsAsync(WaveWarehouseSettings settings, int expectedVersion, CancellationToken cancellationToken = default);

    /// <summary>
    /// The next <paramref name="count"/> timeline <c>Seq</c> values of a setting's stream, taken from the STORED record inside this
    /// transaction (one atomic increment): the LAST value taken. Two writers of the same stream are ordered by the record.
    /// </summary>
    Task<int> TakeSettingsEventSeqAsync(Guid settingsId, int count, CancellationToken cancellationToken = default);

    /// <summary>
    /// Pack §8.19 step 2 (ii) — the mirror of <see cref="PassGateAsync"/> for a pending-order round's membership close: matches only while
    /// the warehouse is NOT wave managed and raises <see cref="WaveWarehouseSettings.GateSeq"/> only (no version condition — a threshold
    /// change in a closed warehouse must not stop the round). False = the warehouse was opened again: the caller abandons its transaction.
    /// </summary>
    Task<bool> PassClosedGateAsync(Guid warehouseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Pack §4.5 (b): applies a round's delta to <see cref="WaveWarehouseSettings.PendingReleaseStuck"/> — read INSIDE this transaction,
    /// written only while the warehouse is not wave managed, never raising the version, at most <paramref name="max"/> entries. Answers what
    /// actually entered and left; <c>Applied = false</c> = the warehouse was opened again (nothing written).
    /// </summary>
    Task<WaveStuckWrite> ApplyStuckDeltaAsync(Guid settingsId, IReadOnlyList<WaveStuckOrder> entering, IReadOnlyCollection<Guid> leaving, int max,
        CancellationToken cancellationToken = default);

    /// <summary>Pack §4.5 (c): empties the stuck list in this transaction (the warehouse becomes wave managed again) and answers what it held.</summary>
    Task<IReadOnlyList<WaveStuckOrder>> ClearStuckAsync(Guid settingsId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Pack §8.19 "Sıralama": the conditional write on the warehouse's setting record IN this transaction — it matches only while the warehouse
    /// is wave managed AND the setting is still at the version the command's pre-check read; it raises
    /// <see cref="WaveWarehouseSettings.GateSeq"/> only (never the version — the user's If-Match stays valid). No match →
    /// <see cref="WaveGateClosedException"/>: the transaction is abandoned.
    /// </summary>
    Task PassGateAsync(Guid warehouseId, int expectedSettingsVersion, CancellationToken cancellationToken = default);
}

/// <summary>What <see cref="IWaveWriteSession.ApplyStuckDeltaAsync"/> did.</summary>
public sealed record WaveStuckWrite(bool Applied, IReadOnlyList<WaveStuckOrder> Entered, IReadOnlyList<WaveStuckOrder> Left, int Count);

/// <summary>A warehouse that is not wave managed, with the scope a pending-order round runs in (the actor = the user who switched it off).</summary>
public sealed record WaveClosedWarehouseRow(Guid WarehouseId, Guid TenantId, Guid LegalEntityId, Guid SettingsId, Guid ActorUserId);

/// <summary>A Releasing wave whose recovery lock has passed, with the scope it is completed in (the actor = the release request's user).</summary>
public sealed record WaveMaintenanceRow(Guid WaveId, Guid TenantId, Guid LegalEntityId, Guid ActorUserId);

/// <summary>
/// The maintenance service's scan (pack §8.6, §8.8; index <c>(TenantId, Status, ReleaseLeaseUntilUtc)</c>): an EXPLICIT cross-tenant read, used
/// by the hosted service only — every row is then processed in its own Tenant + company scope. Read-only.
/// </summary>
public interface IWaveMaintenanceScan
{
    /// <summary><see cref="WaveStatus.Releasing"/> waves whose lock ended before <paramref name="now"/>, at most <paramref name="limit"/>.</summary>
    Task<IReadOnlyList<WaveMaintenanceRow>> ExpiredReleasesAsync(DateTimeOffset now, int limit, IReadOnlyCollection<Guid>? onlyTenants = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Every warehouse whose setting says NOT wave managed, in tenant, company, warehouse order (pack §8.19 "Depolar arası sıra") — read
    /// again at the start of every pass of a round.
    /// </summary>
    Task<IReadOnlyList<WaveClosedWarehouseRow>> ClosedWarehousesAsync(IReadOnlyCollection<Guid>? onlyTenants = null, CancellationToken cancellationToken = default);

    /// <summary>DL-3: the open waves (Released / Picking) the reconcile round visits, each with the scope it runs in.</summary>
    Task<IReadOnlyList<WaveMaintenanceRow>> OpenWavesAsync(IReadOnlyCollection<Guid>? onlyTenants = null, CancellationToken cancellationToken = default);
}
