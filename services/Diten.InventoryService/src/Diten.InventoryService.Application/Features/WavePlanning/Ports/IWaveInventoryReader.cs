namespace Diten.InventoryService.Application.Features.WavePlanning.Ports;

/// <summary>A MOD-0178 / LOCATION read could not be done (pack §8.17, §13) — 503 <c>WAVE_INVENTORY_UNAVAILABLE</c>, nothing written.</summary>
public sealed class WaveInventoryUnavailableException(string message, Exception? inner = null) : Exception(message, inner);

/// <summary>The warehouse a wave is planned for: an Active LOCATION <c>Warehouse</c> of the caller's company.</summary>
public sealed record WaveWarehouse(Guid Id, string Code);

/// <summary>The shipping address members a candidate shows (no street lines).</summary>
public sealed record WaveShipTo(string Name, string Country, string? City, string? PostalCode);

/// <summary>
/// One MOD-0178 outbound as a wave sees it (pack §8.2 rule 2): its status and pick-issuance state decide eligibility, the three counts feed the
/// limit warnings (lines, allocations, planned bins — pack §4.2). Read only.
/// </summary>
public sealed record WaveOutbound(Guid Id, string Number, Guid WarehouseId, string? OrderRef, WaveShipTo ShipTo, string Status, string? PickIssuanceState,
    int LineCount, int AllocationCount, int PlannedTaskCount, IReadOnlyList<Guid> PlannedBinIds, DateTimeOffset CreatedAt)
{
    /// <summary>DL-2: the persisted pick plan — every planned bin of every allocation (pack §8.6 step 2, the route's input).</summary>
    public IReadOnlyList<WaveOutboundPick> Plan { get; init; } = [];

    /// <summary>DL-3: the wave MOD-0178 holds the outbound's pick tasks issued for (null: none, or issued without a wave).</summary>
    public Guid? PickIssuanceWaveId { get; init; }
}

/// <summary>One planned pick of an outbound: the allocation and the bin MOD-0178 planned for it.</summary>
public sealed record WaveOutboundPick(int LineSeq, int AllocSeq, Guid LocationId);

public sealed record WaveCandidateQuery(Guid WarehouseId, string? Search, string? ShipTo, bool IncludeAllocating, IReadOnlyCollection<Guid> ExcludedOutboundIds,
    int Page, int PageSize);

public sealed record WaveCandidatePage(IReadOnlyList<WaveOutbound> Items, long Total);

/// <summary>A pick bin on its LOCATION path (pack §8.7 inputs): its code and the zone key (the Zone's code; without a Zone the StorageLocation's).</summary>
public sealed record WaveBin(Guid Id, string Code, string ZoneKey);

/// <summary>
/// MOD-0180's ONLY way to MOD-0178's outbounds and to LOCATION (pack §2.3 rule 2, AC-16): reads, in process, with <c>Find</c> — never a write,
/// never MOD-0178's repositories. Every read is bound to the caller's Tenant + LegalEntity. A read that cannot be done is
/// <see cref="WaveInventoryUnavailableException"/>.
/// </summary>
public interface IWaveInventoryReader
{
    /// <summary>The warehouse if it is an Active <c>Warehouse</c> node of the caller's company; otherwise null.</summary>
    Task<WaveWarehouse?> WarehouseAsync(Guid warehouseId, CancellationToken cancellationToken = default);

    /// <summary>The outbounds of the caller's company among <paramref name="outboundIds"/> (an unknown / foreign id is simply absent).</summary>
    Task<IReadOnlyList<WaveOutbound>> OutboundsAsync(IReadOnlyCollection<Guid> outboundIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Pack §8.2 rule 2: the outbounds of the warehouse that are <c>Allocated</c> with deferred pick issuance and not excluded, oldest first —
    /// plus, when asked, the <c>Allocating</c> ones (shown grey, not addable).
    /// </summary>
    Task<WaveCandidatePage> CandidatesAsync(WaveCandidateQuery query, CancellationToken cancellationToken = default);

    /// <summary>Pack §4.5 "bekleyen sipariş": <c>Allocated</c> outbounds of the warehouse whose pick issuance is deferred.</summary>
    Task<long> DeferredCountAsync(Guid warehouseId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WaveBin>> BinsAsync(IReadOnlyCollection<Guid> binIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// DL-2 (pack §4.5 "bekleyen sipariş", §8.19): the PENDING orders of the warehouse — <c>Allocated</c> with deferred pick issuance — that
    /// are not excluded, oldest first (created, then id), at most <paramref name="limit"/>; with <paramref name="after"/> only those after
    /// that position, with <paramref name="upTo"/> only those up to and including it (the two halves of the circular read).
    /// </summary>
    Task<IReadOnlyList<WaveOutbound>> PendingAsync(Guid warehouseId, IReadOnlyCollection<Guid> excludedOutboundIds, int limit,
        WavePendingPosition? after = null, WavePendingPosition? upTo = null, CancellationToken cancellationToken = default);

    /// <summary>DL-2: the MOD-0178 pick tasks with these ids, of the caller's company (the tasks a wave's members name).</summary>
    Task<IReadOnlyList<WavePickTask>> TasksAsync(IReadOnlyCollection<Guid> taskIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// DL-3: how the given tasks ended according to MOD-0178's timeline — whether a <c>ClosedShort</c> row exists and the latest of the
    /// <c>Completed</c> / <c>ClosedShort</c> / <c>Cancelled</c> rows. A task without such a row is not in the answer. Read with <c>Find</c> only.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, WaveTaskEnd>> TaskEndsAsync(IReadOnlyCollection<Guid> taskIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// DL-5 (pack §8.16): the <c>Posted</c> confirmations of the pick tasks the given waves opened, made in
    /// <paramref name="fromUtc"/>..<paramref name="toUtc"/> (end excluded) — the wave, the confirming user and the time. A refused or
    /// integrity-error confirmation is not a picked line and is not in the answer. Read with <c>Find</c> only.
    /// </summary>
    Task<IReadOnlyList<WavePickConfirmation>> PickConfirmationsAsync(IReadOnlyCollection<Guid> waveIds, DateTimeOffset fromUtc, DateTimeOffset toUtc,
        CancellationToken cancellationToken = default);
}

/// <summary>A <c>Posted</c> confirmation of a wave's pick task as the KPI series reads it.</summary>
public sealed record WavePickConfirmation(Guid WaveId, Guid ConfirmedBy, DateTimeOffset ConfirmedAtUtc);

public sealed record WaveTaskEnd(bool ClosedShort, DateTimeOffset TerminalAtUtc);

public sealed record WaveTaskConfirmation(int Seq, string Status, string? ErrorCode);

/// <summary>A place in the oldest-first order of a warehouse's pending orders.</summary>
public sealed record WavePendingPosition(DateTimeOffset CreatedAt, Guid OutboundId);

/// <summary>A MOD-0178 pick task as a wave shows it (draft §3.9 <c>WaveTask</c>): read only.</summary>
public sealed record WavePickTask(Guid Id, string Number, string Status, Guid? OutboundId, string? OutboundNumber, int? AllocSeq, Guid FromLocationId,
    decimal PlannedQuantity, decimal ConfirmedQuantity, string BaseUomId, Guid? AssigneeUserId)
{
    /// <summary>DL-3: the task's confirmations as MOD-0178 stores them (sequence, status, refusal code).</summary>
    public IReadOnlyList<WaveTaskConfirmation> Confirmations { get; init; } = [];
}
