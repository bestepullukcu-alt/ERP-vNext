using Diten.InventoryService.Domain.Entities;
using Diten.InventoryService.Domain.WavePlanning.Enums;

namespace Diten.InventoryService.Domain.WavePlanning.Entities;

/// <summary>
/// MOD-0180 wave (pack §3, §4.1) — the mutable head of one pick wave: the eight form fields, the cutoff and the state. It is NOT stock and it
/// writes no stock, reservation, task or outbound (pack §2.3): no member carries a stock total. Every change is a compare-and-set on
/// <see cref="EntityBase.Version"/>. A wave is never deleted — a Draft is cancelled (<see cref="EntityBase.IsDeleted"/> is never true).
/// </summary>
public sealed class Wave : EntityBase
{
    /// <summary><c>{COMPANY}-WAV-{000001}</c> (RCS-001; MOD-0178 temporary counter, type WAV — Q-4 = A). Unique tenant-wide; never changes.</summary>
    public string Number { get; set; } = string.Empty;

    public string CompanyCodePrefix { get; set; } = string.Empty;

    /// <summary>LOCATION warehouse of the company; never changes after creation (pack §4.1).</summary>
    public Guid WarehouseId { get; set; }

    public string? WarehouseCode { get; set; }

    public WaveType WaveType { get; set; }

    /// <summary>The cutoff in the warehouse's own time zone, <c>yyyy-MM-ddTHH:mm</c> (D-3) — what the user typed.</summary>
    public string CutoffLocal { get; set; } = string.Empty;

    /// <summary><see cref="CutoffLocal"/> in <see cref="TimeZoneId"/>, as a UTC instant (pack §8.4) — sorting, risk and KPIs use this.</summary>
    public DateTimeOffset CutoffAtUtc { get; set; }

    /// <summary>IANA id copied from the warehouse setting at creation; never changes after.</summary>
    public string TimeZoneId { get; set; } = string.Empty;

    /// <summary>The local cutoff was an ambiguous (repeated) hour and the earlier offset was taken (pack §8.4).</summary>
    public bool CutoffAmbiguousResolved { get; set; }

    public string? ShipToFilter { get; set; }

    public int? MaxOrders { get; set; }

    public int? MaxLines { get; set; }

    public Guid? ResponsibleUserId { get; set; }

    public string? Note { get; set; }

    public WaveStatus Status { get; set; } = WaveStatus.Draft;

    public Guid CreatedBy { get; set; }

    public Guid? ReleasedBy { get; set; }

    public DateTimeOffset? ReleasedAt { get; set; }

    public Guid? CancelledBy { get; set; }

    public DateTimeOffset? CancelledAt { get; set; }

    public string? CancelReason { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    /// <summary>The create request's key (8–100) and fingerprint — unique per (tenant, company, creator, key).</summary>
    public string IdempotencyKey { get; set; } = string.Empty;

    public string RequestFingerprint { get; set; } = string.Empty;

    /// <summary>The last timeline <c>Seq</c> of this wave's stream (a write's events take the next values in the same compare-and-set write).</summary>
    public int EventSeq { get; set; }

    public Guid CorrelationId { get; set; }

    // ── DL-2: the release (pack §4.1, §8.6, §8.7) ──

    /// <summary>The pick route, written ONCE by the release that makes the wave Released and never recomputed (AC-28); empty before.</summary>
    public List<WavePickPlanItem> PickPlan { get; set; } = [];

    public WaveRouteSummary? RouteSummary { get; set; }

    /// <summary>Only while <see cref="WaveStatus.Releasing"/>: the recovery lock — the maintenance service waits until it has passed (pack §8.6).</summary>
    public DateTimeOffset? ReleaseLeaseUntilUtc { get; set; }

    /// <summary>Only while <see cref="WaveStatus.Releasing"/> / after the release: the request the maintenance service completes as it was sent.</summary>
    public WaveReleaseRequest? ReleaseRequest { get; set; }

    // ── DL-3: every "recall the remaining tasks" of the wave (pack §4.1, §8.9, D-9) ──

    public List<WaveRecall> Recalls { get; set; } = [];
}

/// <summary>One recall of a released wave: who, when, why, and which orders were withdrawn or had already started (pack §4.1).</summary>
public sealed class WaveRecall
{
    public Guid By { get; set; }

    public DateTimeOffset At { get; set; }

    public string Reason { get; set; } = string.Empty;

    public List<Guid> WithdrawnOutboundIds { get; set; } = [];

    public List<Guid> StartedOutboundIds { get; set; } = [];

    public WaveRecall Copy() => new()
    {
        By = By, At = At, Reason = Reason, WithdrawnOutboundIds = [.. WithdrawnOutboundIds], StartedOutboundIds = [.. StartedOutboundIds]
    };
}

/// <summary>Pack §4.1 <c>ReleaseRequest</c>: the release request as sent, so a recovery finishes the SAME request.</summary>
public sealed class WaveReleaseRequest
{
    public string IdempotencyKey { get; set; } = string.Empty;

    public string RequestFingerprint { get; set; } = string.Empty;

    public Guid ActorUserId { get; set; }

    public bool ConfirmLimitOverride { get; set; }

    public WaveReleaseRequest Copy() => (WaveReleaseRequest)MemberwiseClone();
}

/// <summary>
/// One planned pick of a released wave in route order (pack §4.1 <c>PickPlan[]</c>, §8.7): an allocation's planned bin of a member order and
/// its <see cref="Sequence"/> 1..n. Written ONCE by the release and never changed or recomputed (AC-28) — a recovery reads it as it is.
/// </summary>
public sealed class WavePickPlanItem
{
    public int Sequence { get; set; }

    public Guid OutboundId { get; set; }

    public int LineSeq { get; set; }

    public int AllocSeq { get; set; }

    public Guid LocationId { get; set; }

    public string BinCode { get; set; } = string.Empty;

    public string ZoneKey { get; set; } = string.Empty;

    public string? Aisle { get; set; }

    public int? Rack { get; set; }

    public int? Level { get; set; }

    public int? Position { get; set; }

    /// <summary>The bin code is not in the bulk format: the pick is placed after the zone's parsed picks, in code order (pack §8.7 rule 5).</summary>
    public bool RouteFallback { get; set; }

    public WavePickPlanItem Copy() => (WavePickPlanItem)MemberwiseClone();
}

/// <summary>Pack §4.1 <c>RouteSummary</c>: what the route computation produced, stored with the plan.</summary>
public sealed class WaveRouteSummary
{
    public int TaskCount { get; set; }

    public int FallbackCount { get; set; }

    /// <summary>Sum of the Manhattan steps between consecutive parsed picks (pack §8.7 "Ölçü"); fallback picks are not measured.</summary>
    public int ProxyDistance { get; set; }

    public DateTimeOffset ComputedAtUtc { get; set; }

    public string Algorithm { get; set; } = string.Empty;

    public WaveRouteSummary Copy() => (WaveRouteSummary)MemberwiseClone();
}

/// <summary>
/// One wave–outbound membership (pack §4.2). The order enters WHOLE (D-8); the counts are copied from the MOD-0178 outbound when it is added
/// (lines, allocations, planned bins) and feed the limit warnings only — they are not stock. A partial unique index on
/// (tenant, company, outbound) where <see cref="Active"/> keeps an order in at most one active wave.
/// </summary>
public sealed class WaveOrder : EntityBase
{
    public Guid WaveId { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid OutboundId { get; set; }

    public string OutboundNumber { get; set; } = string.Empty;

    public int LineCount { get; set; }

    public int AllocationCount { get; set; }

    public int PlannedTaskCount { get; set; }

    public WaveOrderState State { get; set; } = WaveOrderState.Planned;

    /// <summary>True while <see cref="State"/> is Planned or Issued; false otherwise.</summary>
    public bool Active { get; set; } = true;

    public Guid AddedBy { get; set; }

    public DateTimeOffset AddedAt { get; set; }

    public WaveOrderAddedVia AddedVia { get; set; }

    /// <summary>The user who closed the membership; absent on a system close.</summary>
    public Guid? ClosedBy { get; set; }

    public DateTimeOffset? ClosedAt { get; set; }

    public string? CloseReason { get; set; }

    // ── DL-2: what MOD-0178's port opened for this order (pack §4.2); written once with <see cref="WaveOrderState.Issued"/> ──

    public List<Guid> IssuedTaskIds { get; set; } = [];

    public List<string> IssuedTaskNumbers { get; set; } = [];

    public DateTimeOffset? IssuedAtUtc { get; set; }

    /// <summary>DL-3 (D-13): the wave the order was moved to by "move to the next wave"; null otherwise.</summary>
    public Guid? MovedToWaveId { get; set; }
}

/// <summary>
/// Insert-only timeline (pack §4.3), written in the same transaction as the change it records; never deleted. <see cref="WaveId"/> is the
/// STREAM id: the wave's id on a wave event, the setting record's id on a setting event (<see cref="Stream"/> tells them apart). The key event of
/// a command carries its request key, operation and fingerprint.
/// </summary>
public sealed class WaveEvent : EntityBase
{
    public Guid WaveId { get; set; }

    public WaveEventStream Stream { get; set; }

    public int Seq { get; set; }

    public WaveEventKind Kind { get; set; }

    public Guid? ActorUserId { get; set; }

    public bool System { get; set; }

    public DateTimeOffset At { get; set; }

    public string? RequestOp { get; set; }

    public string? IdempotencyKey { get; set; }

    public string? RequestFingerprint { get; set; }

    public Dictionary<string, string?> Data { get; set; } = [];

    public Guid CorrelationId { get; set; }
}

/// <summary>
/// The wave setting of one warehouse (pack §4.5): one record per (tenant, company, warehouse). No record = not wave managed, default
/// thresholds, no time zone. <see cref="GateSeq"/> is a SYSTEM counter raised by every membership write of the warehouse in its own transaction
/// (pack §8.19 "Sıralama") — it is not <see cref="EntityBase.Version"/> and does not disturb the user's If-Match.
/// </summary>
/// <summary>
/// MOD-0180 DL-3 — one row of the exception queue (pack §4.4; collection <c>wms_wave_exceptions</c>). <see cref="SubjectKey"/> is the
/// detection key <c>{Kind}:{waveId}[:{outboundId}[:{taskId}[:{seq}]]]</c>, unique per tenant + company: the same condition never opens a
/// second row, also not after the first one was Ignored. Never deleted; <see cref="EntityBase.Version"/> is the If-Match of its actions.
/// It carries no stock and no quantity — the subject is named by ids and display copies of numbers only.
/// </summary>
public sealed class WaveException : EntityBase
{
    public Guid WaveId { get; set; }

    /// <summary>Display copy of the wave's number (the queue lists it without reading the wave).</summary>
    public string WaveNumber { get; set; } = string.Empty;

    public Guid WarehouseId { get; set; }

    public WaveExceptionKind Kind { get; set; }

    public string SubjectKey { get; set; } = string.Empty;

    /// <summary>The order the exception is about; none for <see cref="WaveExceptionKind.CutoffMissed"/> (the wave itself).</summary>
    public Guid? OutboundId { get; set; }

    public string? OutboundNumber { get; set; }

    public Guid? TaskId { get; set; }

    public string? TaskNumber { get; set; }

    public int? LineSeq { get; set; }

    /// <summary>When it was detected: the reconcile round's time, or the release's time for an exception the release opens (CT decision 2026-11-14).</summary>
    public DateTimeOffset DetectedAt { get; set; }

    public WaveExceptionStatus Status { get; set; } = WaveExceptionStatus.Open;

    public WaveExceptionResolution? Resolution { get; set; }
}

/// <summary>How and by whom an exception was closed (pack §4.4); <see cref="By"/> is null for the system's own close.</summary>
public sealed class WaveExceptionResolution
{
    public WaveExceptionAction Action { get; set; }

    public Guid? TargetWaveId { get; set; }

    public Guid? By { get; set; }

    public DateTimeOffset At { get; set; }

    public string? Reason { get; set; }

    public WaveExceptionResolution Copy() => (WaveExceptionResolution)MemberwiseClone();
}

public sealed class WaveWarehouseSettings : EntityBase
{
    public Guid WarehouseId { get; set; }

    public bool WaveManaged { get; set; }

    public string? TimeZoneId { get; set; }

    public int RiskMinutesBeforeCutoff { get; set; }

    public int RiskProgressPercent { get; set; }

    public int PendingTaskMinutes { get; set; }

    public int GateSeq { get; set; }

    /// <summary>
    /// The last timeline <c>Seq</c> of this setting's stream. Taken INSIDE the writing transaction from the stored record (never from a
    /// copy read earlier): a pending-order round and a setting write may add rows to the same stream at the same time.
    /// </summary>
    public int EventSeq { get; set; }

    /// <summary>
    /// SYSTEM list (pack §4.5 r4 / r5): the pending orders of a warehouse that is NOT wave managed whose automatic task opening failed for a
    /// reason of the order itself. Written only when the list changes, only while <see cref="WaveManaged"/> is false, never raising
    /// <see cref="EntityBase.Version"/>; emptied when the warehouse becomes wave managed again.
    /// </summary>
    public List<WaveStuckOrder> PendingReleaseStuck { get; set; } = [];
}

/// <summary>
/// One stuck pending order (pack §4.5): <see cref="Code"/> is a STABLE category — <c>OutboundUnreadable</c>, <c>PlanInconsistent</c>,
/// <c>Unexpected</c> or <c>RepeatedConnectionError</c> — of the order's FIRST failure, never an exception type's name.
/// </summary>
public sealed class WaveStuckOrder
{
    public Guid OutboundId { get; set; }

    public string OutboundNumber { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public DateTimeOffset FirstFailedAtUtc { get; set; }
}

/// <summary>The shipping address members a wave candidate shows (WAREHOUSE-OUTBOUND <c>Address</c> without its street lines).</summary>
public sealed class WaveOutboundAddress
{
    public string Name { get; set; } = string.Empty;

    public string Country { get; set; } = string.Empty;

    public string? City { get; set; }

    public string? PostalCode { get; set; }
}

public sealed class WaveOutboundPlannedBin
{
    public Guid LocationId { get; set; }
}

public sealed class WaveOutboundAllocation
{
    public int AllocSeq { get; set; }

    public List<WaveOutboundPlannedBin> PlannedBins { get; set; } = [];
}

public sealed class WaveOutboundLine
{
    public int LineSeq { get; set; }

    public List<WaveOutboundAllocation> Allocations { get; set; } = [];
}

/// <summary>MOD-0178's pick issuance mark on an outbound (pack §5.1 X-1, written by MOD-0178 from DL-2 on): <c>Deferred</c> or <c>Issued</c>.</summary>
public sealed class WaveOutboundPickIssuance
{
    public string? State { get; set; }

    public Guid? WaveId { get; set; }
}

/// <summary>MOD-0180's READ-ONLY view of a MOD-0178 pick task (<c>wms_tasks</c>) a wave opened: the members the wave's task list shows.</summary>
public sealed class WaveTaskDocument : EntityBase
{
    public string Number { get; set; } = string.Empty;

    /// <summary>MOD-0178 <c>WarehouseTaskStatus</c> by name.</summary>
    public string Status { get; set; } = string.Empty;

    public Guid? OutboundId { get; set; }

    public string? OutboundNumber { get; set; }

    public int? AllocSeq { get; set; }

    public Guid FromLocationId { get; set; }

    public decimal PlannedQuantity { get; set; }

    public decimal ConfirmedQuantity { get; set; }

    public string BaseUomId { get; set; } = string.Empty;

    public Guid? AssigneeUserId { get; set; }

    /// <summary>DL-3: the confirmations MOD-0178 recorded on the task (read only — the refusal code and "was it touched").</summary>
    public List<WaveTaskConfirmationDocument> Confirmations { get; set; } = [];

    /// <summary>DL-5: the wave that opened the task (MOD-0178's <c>WaveRef</c>, pack X-2) — the KPI read finds a wave's tasks by it. Read only.</summary>
    public WaveTaskWaveRefDocument? WaveRef { get; set; }
}

/// <summary>DL-5 read class: the wave a MOD-0178 pick task names — only its id.</summary>
public sealed class WaveTaskWaveRefDocument
{
    public Guid WaveId { get; set; }
}

/// <summary>DL-3 read class: one confirmation of a MOD-0178 task — only the members the reconcile round reads.</summary>
public sealed class WaveTaskConfirmationDocument
{
    public int Seq { get; set; }

    public string Status { get; set; } = string.Empty;

    public string? ErrorCode { get; set; }

    /// <summary>DL-5 (pack §8.16): who confirmed — the picker of the lines-per-hour series.</summary>
    public Guid ConfirmedBy { get; set; }

    /// <summary>DL-5 (pack §8.16): when the confirmation was made.</summary>
    public DateTimeOffset ConfirmedAtUtc { get; set; }
}

/// <summary>DL-3 read class: a row of MOD-0178's task timeline (<c>wms_task_events</c>) — only its task, kind and time. Never written here.</summary>
public sealed class WaveTaskEventDocument : EntityBase
{
    public Guid TaskId { get; set; }

    public string Kind { get; set; } = string.Empty;

    public DateTimeOffset AtUtc { get; set; }
}

/// <summary>
/// MOD-0180's READ-ONLY view of a MOD-0178 outbound document (<c>wms_outbound_shipments</c>): only the members a wave needs. MOD-0180 never
/// writes this collection (pack §2.3 rule 2) — it is read with <c>Find</c> only; every other member of the document is ignored.
/// </summary>
public sealed class WaveOutboundDocument : EntityBase
{
    public string OutboundNumber { get; set; } = string.Empty;

    public Guid WarehouseId { get; set; }

    public string? OrderRef { get; set; }

    public WaveOutboundAddress ShipTo { get; set; } = new();

    /// <summary>MOD-0178 <c>OutboundStatus</c> by name.</summary>
    public string Status { get; set; } = string.Empty;

    public List<WaveOutboundLine> Lines { get; set; } = [];

    public WaveOutboundPickIssuance? PickIssuance { get; set; }
}
