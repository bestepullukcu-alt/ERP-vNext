using Diten.InventoryService.Application.Features.WavePlanning;

namespace Diten.InventoryService.Application.Features.Waves;

// WMS-WAVE-BUNDLE v1 draft §3 — every DTO of the DL-1 wave surface (Golden Slim: one models file). Empty optional members are not written
// (draft §1 rule 4; the service's serializer skips nulls).

/// <summary>Draft §3.1 <c>limitWarnings[]</c> — an exceeded business limit (written, never refused — D-7).</summary>
public sealed record WaveLimitWarningDto(string Kind, int Limit, int Actual);

/// <summary>Draft §3.1 DL-2 member <c>routeSummary</c> — written with the release, absent before.</summary>
public sealed record WaveRouteSummaryDto(int TaskCount, int FallbackCount, int ProxyDistance, string ComputedAtUtc, string Algorithm);

/// <summary>Draft §3.1 <c>Wave</c>.</summary>
public sealed record WaveDto
{
    public required string WaveId { get; init; }
    public required string Number { get; init; }
    public required string WarehouseId { get; init; }
    public required string WarehouseCode { get; init; }
    public required string WaveType { get; init; }
    public required string CutoffLocal { get; init; }
    public required string CutoffAtUtc { get; init; }
    public required string TimeZoneId { get; init; }

    /// <summary>Written only when true (the cutoff was an ambiguous local hour; the earlier offset was taken).</summary>
    public bool? CutoffAmbiguousResolved { get; init; }

    public string? ShipToFilter { get; init; }
    public int? MaxOrders { get; init; }
    public int? MaxLines { get; init; }
    public string? ResponsibleUserId { get; init; }
    public string? Note { get; init; }
    public required string Status { get; init; }
    public required int OrderCount { get; init; }
    public required int LineCount { get; init; }
    public required int PlannedTaskCount { get; init; }

    /// <summary>Written only while a business limit is exceeded.</summary>
    public IReadOnlyList<WaveLimitWarningDto>? LimitWarnings { get; init; }

    public required string CreatedBy { get; init; }
    public required string CreatedAt { get; init; }
    public string? UpdatedAt { get; init; }
    public string? ReleasedBy { get; init; }
    public string? ReleasedAt { get; init; }
    public string? CancelledBy { get; init; }
    public string? CancelledAt { get; init; }
    public string? CancelReason { get; init; }
    public string? CompletedAt { get; init; }
    public WaveRouteSummaryDto? RouteSummary { get; init; }

    /// <summary>DL-3 (draft §3.1): computed at read time for a wave that issued tasks; absent otherwise. Never stored.</summary>
    public WaveProgressDto? Progress { get; init; }

    /// <summary>DL-3 (pack §8.11): computed at read time together with <see cref="Progress"/>; absent otherwise.</summary>
    public bool? AtRisk { get; init; }

    /// <summary>DL-3 (pack §4.1): the recalls of the wave; absent when there is none.</summary>
    public IReadOnlyList<WaveRecallDto>? Recalls { get; init; }

    public required int Version { get; init; }
    public string ContractVersion { get; init; } = WaveContract.ContractVersion;
}

/// <summary>Draft §3.2 <c>WaveOrder</c>.</summary>
public sealed record WaveOrderDto
{
    public required string WaveId { get; init; }
    public required string OutboundId { get; init; }
    public required string OutboundNumber { get; init; }
    public required int LineCount { get; init; }
    public required int AllocationCount { get; init; }
    public required int PlannedTaskCount { get; init; }
    public required string State { get; init; }
    public required string AddedBy { get; init; }
    public required string AddedAt { get; init; }
    public required string AddedVia { get; init; }
    public string? ClosedBy { get; init; }
    public string? ClosedAt { get; init; }
    public string? CloseReason { get; init; }
    public IReadOnlyList<string>? IssuedTaskNumbers { get; init; }
    public string? IssuedAtUtc { get; init; }

    /// <summary>DL-3 (D-13): the wave the order was moved to; absent otherwise.</summary>
    public string? MovedToWaveId { get; init; }

    /// <summary>
    /// DL-4 (owner decision K-5, Beste 2026-11-18; draft §3.2): computed at read time for an <c>Issued</c> membership, absent otherwise —
    /// <c>NotStarted | InProgress | Done</c> from the order's pick tasks of THIS wave. MOD-0178's own status is never put on the wire.
    /// </summary>
    public string? PickStatus { get; init; }

    /// <summary>DL-4 (K-5): <c>Packed</c> when the outbound is Packed, ReadyToShip or Shipped, else <c>Pending</c>; absent unless Issued.</summary>
    public string? PackStatus { get; init; }

    /// <summary>DL-4 (K-5): <c>Shipped | ReadyToShip | Pending</c>; absent unless Issued.</summary>
    public string? ShipStatus { get; init; }

    public required int Version { get; init; }
}

/// <summary>
/// Draft §3.1 DL-3 <c>progress</c> — whole percentages of counts (pack §8.8), never of quantities. DL-4 (owner decision K-3, Beste
/// 2026-11-18): <c>pickTasksDone</c> / <c>pickTasksTotal</c> — the numerator and the denominator of the picking percentage (the tasks of
/// withdrawn orders left out), read at the same moment.
/// </summary>
public sealed record WaveProgressDto(int PickPercent, int PackPercent, int ShipPercent, int ReadyToShipCount, int PickTasksDone, int PickTasksTotal);

/// <summary>Pack §4.1 <c>Recalls[]</c>.</summary>
public sealed record WaveRecallDto(string By, string At, string Reason, IReadOnlyList<string> WithdrawnOutboundIds, IReadOnlyList<string> StartedOutboundIds);

/// <summary>Draft §3.9 <c>WaveRecallResult</c> rows.</summary>
public sealed record WaveRecallOrderDto(string OutboundId, string OutboundNumber);

public sealed record WaveRecallFailureDto(string OutboundId, string Code);

/// <summary>Draft §3.9 <c>WaveRecallResult</c>: a partial failure is a 200 with its rows in <see cref="Failed"/> (pack §8.9).</summary>
public sealed record WaveRecallResultDto(WaveDto Wave, IReadOnlyList<WaveRecallOrderDto> Withdrawn, IReadOnlyList<WaveRecallOrderDto> Started,
    IReadOnlyList<WaveRecallFailureDto> Failed);

/// <summary>Draft §3.9 <c>WaveException.resolution</c>.</summary>
public sealed record WaveExceptionResolutionDto
{
    public required string Action { get; init; }
    public string? TargetWaveId { get; init; }
    public string? By { get; init; }
    public required string At { get; init; }
    public string? Reason { get; init; }
}

/// <summary>Draft §3.9 <c>WaveException</c> (pack §4.4). <c>outboundId</c> / <c>outboundNumber</c> are absent for <c>CutoffMissed</c> — the subject is the wave.</summary>
public sealed record WaveExceptionDto
{
    public required string ExceptionId { get; init; }
    public required string WaveId { get; init; }
    public required string WaveNumber { get; init; }
    public required string WarehouseId { get; init; }
    public required string Kind { get; init; }
    public string? OutboundId { get; init; }
    public string? OutboundNumber { get; init; }
    public string? TaskId { get; init; }
    public string? TaskNumber { get; init; }
    public int? LineSeq { get; init; }
    public required string DetectedAt { get; init; }
    public required string Status { get; init; }
    public WaveExceptionResolutionDto? Resolution { get; init; }
    public required int Version { get; init; }
}

public sealed record WaveExceptionPageDto(IReadOnlyList<WaveExceptionDto> Items, long Total, int Page, int PageSize, string ContractVersion = WaveContract.ContractVersion);

/// <summary>Draft §4.2 <c>resolveWaveException</c> answer: the exception and, when the action touched them, the wave and the target wave.</summary>
public sealed record WaveResolveResultDto
{
    public required WaveExceptionDto Exception { get; init; }
    public WaveDto? Wave { get; init; }
    public WaveDto? TargetWave { get; init; }
}

/// <summary>Draft §3.9 <c>WaveDashboard</c> (pack §8.15): the KPI counts of a warehouse, computed at read time.</summary>
public sealed record WaveDashboardDto
{
    public required long ReleasedToday { get; init; }
    public required int Open { get; init; }
    public required int AtRisk { get; init; }
    public int? AvgCompletionMinutes7d { get; init; }
    public required long OpenExceptions { get; init; }
    public required long DeferredNotInWave { get; init; }
}

/// <summary>Draft §3.3 <c>WaveEvent</c> — the actor is a user (<see cref="ActorUserId"/>) or the system (<see cref="System"/> = true).</summary>
public sealed record WaveEventDto
{
    public required string EventId { get; init; }
    public required string WaveId { get; init; }
    public required int Seq { get; init; }
    public required string Kind { get; init; }
    public string? ActorUserId { get; init; }
    public bool? System { get; init; }
    public required string AtUtc { get; init; }
    public required IReadOnlyDictionary<string, string> Data { get; init; }
}

/// <summary>Draft §3.4 <c>stuckOrders[]</c> (DL-2 fills it; DL-1 always answers an empty list).</summary>
public sealed record WaveStuckOrderDto(string OutboundId, string OutboundNumber, string Code, string FirstFailedAtUtc);

/// <summary>Draft §3.4 <c>WaveWarehouseSettings</c> — no record yet = the defaults with <c>version: 0</c>.</summary>
public sealed record WaveWarehouseSettingsDto
{
    public required string WarehouseId { get; init; }
    public required bool WaveManaged { get; init; }
    public string? TimeZoneId { get; init; }
    public required int RiskMinutesBeforeCutoff { get; init; }
    public required int RiskProgressPercent { get; init; }
    public required int PendingTaskMinutes { get; init; }
    public required long DeferredOrderCount { get; init; }
    public required long ReleasingOrderCount { get; init; }
    public required IReadOnlyList<WaveStuckOrderDto> StuckOrders { get; init; }

    /// <summary>DL-2 (draft §3.9 <c>PendingRelease</c>): only on the answer of the write that switched wave management off.</summary>
    public WavePendingReleaseDto? PendingRelease { get; init; }
    public required int Version { get; init; }
    public string ContractVersion { get; init; } = WaveContract.ContractVersion;
}

public sealed record WaveShipToDto
{
    public required string Name { get; init; }
    public required string Country { get; init; }
    public string? City { get; init; }
    public string? PostalCode { get; init; }
}

/// <summary>Draft §3.5 <c>WaveCandidate</c> — a row of the planner's left list and of "Suggest".</summary>
public sealed record WaveCandidateDto
{
    public required string OutboundId { get; init; }
    public required string OutboundNumber { get; init; }
    public string? OrderRef { get; init; }
    public required WaveShipToDto ShipTo { get; init; }
    public required int LineCount { get; init; }
    public required int AllocationCount { get; init; }
    public required int PlannedTaskCount { get; init; }
    public required string CreatedAt { get; init; }
    public required bool Eligible { get; init; }
    public string? IneligibleReason { get; init; }
}

/// <summary>Draft §3.6 — one row of an add / remove answer.</summary>
public sealed record WaveOrderRowDto(string OutboundId, string Outcome, WaveOrderDto? Order = null);

/// <summary>Draft §3.6 <c>WaveOrdersResult</c>.</summary>
public sealed record WaveOrdersResultDto(WaveDto Wave, IReadOnlyList<WaveOrderRowDto> Orders, string ContractVersion = WaveContract.ContractVersion);

public sealed record WaveLoadZoneDto
{
    public required string ZoneKey { get; init; }
    public string? Aisle { get; init; }
    public required int PlannedTaskCount { get; init; }
    public required int OrderCount { get; init; }
}

public sealed record WaveLoadPickerDto(string UserId, int TaskCount);

/// <summary>Draft §3.7 <c>WaveLoad</c>.</summary>
public sealed record WaveLoadDto(IReadOnlyList<WaveLoadZoneDto> Zones, IReadOnlyList<WaveLoadPickerDto> Pickers, string ContractVersion = WaveContract.ContractVersion);

public sealed record WavePageDto(IReadOnlyList<WaveDto> Items, long Total, int Page, int PageSize, string ContractVersion = WaveContract.ContractVersion);

public sealed record WaveOrderPageDto(IReadOnlyList<WaveOrderDto> Items, long Total, int Page, int PageSize, string ContractVersion = WaveContract.ContractVersion);

public sealed record WaveEventPageDto(IReadOnlyList<WaveEventDto> Items, long Total, int Page, int PageSize, string ContractVersion = WaveContract.ContractVersion);

public sealed record WaveCandidatePageDto(IReadOnlyList<WaveCandidateDto> Items, long Total, int Page, int PageSize,
    string ContractVersion = WaveContract.ContractVersion);

/// <summary>Draft §4.1 <c>listWaveSuggestions</c> — what "Suggest" proposes; nothing is written.</summary>
public sealed record WaveSuggestionsDto(IReadOnlyList<WaveCandidateDto> Items, string LimitedBy, string ContractVersion = WaveContract.ContractVersion);

/// <summary>The Draft form (draft §4.1 create / update body without the key): the eight form fields (pack §4.1, form_field_count = 8).</summary>
public sealed record WaveFormInput(Guid WarehouseId, string WaveType, string CutoffLocal, string? ShipToFilter, int? MaxOrders, int? MaxLines,
    Guid? ResponsibleUserId, string? Note);

/// <summary>The warehouse setting a user writes (draft §4.1 <c>updateWaveWarehouseSettings</c> without key and reason).</summary>
public sealed record WaveSettingsInput(bool WaveManaged, string? TimeZoneId, int RiskMinutesBeforeCutoff, int RiskProgressPercent, int PendingTaskMinutes);

// ── DL-2: switching wave management off (draft §3.9 PendingRelease) ──

public sealed record WavePendingFailureDto(string OutboundId, string OutboundNumber, string Code);

public sealed record WavePendingReleaseDto(int IssuedCount, IReadOnlyList<WavePendingFailureDto> Failed, long RemainingCount, string? StopReason = null);

/// <summary>What one batch of a pending-order round did (the internal answer of <c>ReleasePendingOrdersCommand</c>).</summary>
public sealed record WavePendingBatchDto(string SettingsId, int IssuedCount, IReadOnlyList<WavePendingFailureDto> Failed, string? StopReason, bool Changed);

// ── DL-2: the release (draft §3.9) ──

/// <summary>An order the release could not open tasks for, with the port's code (draft §3.9 <c>excludedOrders[]</c>).</summary>
public sealed record WaveExcludedOrderDto(string OutboundId, string OutboundNumber, string Code);

/// <summary>Draft §3.9 <c>WaveTask</c>: a pick task of the wave in route order — MOD-0178's task with the stored plan's place and bin.</summary>
public sealed record WaveTaskDto
{
    public required string TaskId { get; init; }
    public required string TaskNumber { get; init; }
    public required string OutboundId { get; init; }
    public required string OutboundNumber { get; init; }
    public required int Sequence { get; init; }
    public required string FromLocationId { get; init; }
    public required string BinCode { get; init; }
    public required string ZoneKey { get; init; }
    public bool? RouteFallback { get; init; }
    public required string Status { get; init; }
    public string? AssigneeUserId { get; init; }
    public required string PlannedQuantity { get; init; }
    public required string ConfirmedQuantity { get; init; }
    public required string BaseUomId { get; init; }
}

public sealed record WaveTaskPageDto(IReadOnlyList<WaveTaskDto> Items, long Total, int Page, int PageSize, string ContractVersion = WaveContract.ContractVersion);

/// <summary>Draft §3.9 <c>WaveReleaseResult</c>.</summary>
public sealed record WaveReleaseResultDto(WaveDto Wave, int IssuedOrderCount, int IssuedTaskCount, IReadOnlyList<WaveExcludedOrderDto> ExcludedOrders,
    string ContractVersion = WaveContract.ContractVersion);
