namespace Diten.CrmService.Application.Features.VisitReport;

// ---------------------------------------------------------------------------------------------------------------
// MOD-0155 FU02 — every DTO / read model / command-input of the VisitReport feature, in ONE file (the single documented
// exception to the one-public-type-per-file convention). TenantId appears in NO payload: it is server-resolved from the
// claim. ExecutedAt is surfaced as an ISO-8601 string; the reschedule intent is an ISO "yyyy-MM-dd" DateOnly string.
// ---------------------------------------------------------------------------------------------------------------

// ── read models ────────────────────────────────────────────────────────────────────────────────────────────────

/// <summary>One row of the report list.</summary>
public sealed record VisitReportListItemDto(
    Guid VisitReportId,
    Guid PlannedVisitId,
    string ExecutionOutcome,
    string ReportStatus,
    int? ActualStageIndex,
    bool? MatchedPlan,
    string? OutcomeCode,
    bool FollowUpRequired,
    string ReportedByResourceId,
    DateTimeOffset ExecutedAt,
    DateTimeOffset? SubmittedAt,
    DateTimeOffset? AmendedAt,
    int AmendmentCount,
    int Version);

public sealed record VisitReportListDto(IReadOnlyList<VisitReportListItemDto> Items, int TotalCount);

/// <summary>The full report detail.</summary>
public sealed record VisitReportDetailDto(
    Guid VisitReportId,
    Guid PlannedVisitId,
    string ExecutionOutcome,
    string ReportStatus,
    VisitReportContentActualsDto? ContentActuals,
    IReadOnlyList<VisitReportSampleDto> Samples,
    VisitReportFeedbackDto? Feedback,
    string? ReasonCode,
    string? RescheduleToDate,
    string? RescheduleNotes,
    string ReportedByResourceId,
    DateTimeOffset ExecutedAt,
    DateTimeOffset? SubmittedAt,
    DateTimeOffset? AmendedAt,
    IReadOnlyList<VisitReportAmendmentDto> Amendments,
    bool IsDraft,
    bool IsSubmitted,
    bool IsAmended,
    int Version,
    DateTimeOffset CreatedAt,
    string? CreatedBy,
    DateTimeOffset? UpdatedAt,
    string? UpdatedBy,
    // WP-VW-W4 (W4-BE-a, additive) — the schema (1 | 2), the v2 kind and sections (null / empty on a v1 report).
    int SchemaVersion = 1,
    string? ReportKind = null,
    Domain.Entities.VisitReportGeneral? General = null,
    IReadOnlyList<Domain.Entities.VisitReportProductSection>? ProductSections = null,
    Domain.Entities.VisitReportDoctorLevel? Doctor = null,
    Domain.Entities.VisitReportPharmacy? Pharmacy = null,
    Domain.Entities.VisitReportSafety? Safety = null,
    Domain.Entities.VisitReportFollowUp? FollowUp = null);

public sealed record VisitReportContentActualsDto(
    Guid? JourneyId,
    Guid? StageId,
    int? StageIndex,
    string? StageCode,
    bool MatchedPlan,
    string? JourneyDisplayName,
    string? StageDisplayName);

public sealed record VisitReportSampleDto(string ItemType, Guid? ItemId, int Quantity, string? Notes);

public sealed record VisitReportFeedbackDto(
    string? DoctorFeedback, string OutcomeCode, bool FollowUpRequired, string? FollowUpNotes);

public sealed record VisitReportAmendmentDto(
    DateTimeOffset At, string ByResourceId, string Reason, IReadOnlyList<string> ChangedFields,
    // WP-VW-W4 (W4-BE-a, additive) — every changed value with its old and new JSON value.
    IReadOnlyList<Domain.Entities.VisitReportAmendmentChange>? Changes = null);

// ── calendar read (D-CALENDAR-UI = A) ──────────────────────────────────────────────────────────────────────────

/// <summary>One calendar cell: an FU01 PlannedVisit atom in the window joined with its FU02 report state.</summary>
public sealed record VisitCalendarItemDto(
    Guid PlannedVisitId,
    string VisitCode,
    string PlannedDate,
    string? PlannedStartTime,
    string? PlannedEndTime,
    int? SlotSequenceOrder,
    string? SlotStartTime,
    string TargetType,
    Guid TargetId,
    string? ResourceId,
    string PlanStatus,
    Guid? PlannedJourneyId,
    Guid? PlannedStageId,
    int? PlannedStageIndex,
    // report state (null when no report exists yet)
    Guid? VisitReportId,
    string ReportState,          // none | draft | submitted | amended
    string? ExecutionOutcome,
    int? ActualStageIndex,
    bool? MatchedPlan,
    // WP-VP-2 (B-8, additive) — the target's display name read at read time (doctor / institution) + passive flag.
    string? TargetDisplayName = null,
    bool TargetInactive = false,
    // WP-E2E-FIX-1 (E9-B2, additive) — "what do I present": a summary of the plan atom's ContentItems (product, role,
    // journey, stage, step titles). Read from the atom itself, no extra query. Empty when the atom carries no items.
    IReadOnlyList<VisitCalendarPlannedContentDto>? PlannedContent = null,
    // WP-VW-W1 (additive) — the plan's cancellation reason (incl. week_reopened); the derived work status (never stored,
    // see VisitWorkStatus), the report deadline (UTC, last reportable second) and the "lock + notify manager" flag.
    string? CancellationReason = null,
    string? WorkStatus = null,
    DateTimeOffset? ReportDeadline = null,
    bool ManagerAttention = false,
    // WP-VW-W3 (BE-a, additive) — the visit's execution: id, started | finished, and the SERVER instants.
    Guid? ExecutionId = null,
    string? ExecutionStatus = null,
    DateTimeOffset? StartedAt = null,
    DateTimeOffset? FinishedAt = null);

/// <summary>WP-E2E-FIX-1 — one planned content item of a calendar cell (one product line of the plan atom).</summary>
public sealed record VisitCalendarPlannedContentDto(
    Guid ProductId,
    string? ProductCode,
    string Role,
    Guid JourneyId,
    string? JourneyCode,
    Guid StageId,
    int StageIndex,
    string? StageCode,
    string? StageName,
    IReadOnlyList<VisitCalendarPlannedStepDto> Steps,
    // WP-VW-W1 (additive) — the product's name: the snapshot frozen at approval (4G), else one bulk MDM read (fail-open).
    string? ProductName = null,
    // WP-VW-W3-FIX-2 (additive, last) — the item's frozen warnings: a product without content says why
    // (no_approved_content | ambiguous_journey …). Null only from an older writer.
    IReadOnlyList<string>? Warnings = null,
    // WP-VW-W4-FIX-e (additive, last) — the item's source (play · rep-pick · last-visit · portfolio · rep-extra; an older
    // item reads play): the workspace locks the plan items and edits only the extras (§0.3).
    string? Source = null);

/// <summary>One step of a planned product. WP-VW-W3 (BE-a, additive) — the step's planned minutes (the path step's
/// estimate frozen on the plan) and the knowledge content it shows.</summary>
public sealed record VisitCalendarPlannedStepDto(string? Title, string? Type, int? Minutes = null, Guid? ContentId = null);

public sealed record VisitCalendarDto(
    string From, string To, IReadOnlyList<VisitCalendarItemDto> Items, int TotalCount);

// ── command inputs (embedded blocks reaching the write path) ───────────────────────────────────────────────────

public sealed record VisitReportContentActualsInput(
    Guid? JourneyId,
    Guid? StageId,
    int? StageIndex,
    string? StageCode,
    bool? MatchedPlan,
    string? JourneyDisplayName,
    string? StageDisplayName);

public sealed record VisitReportSampleInput(string? ItemType, Guid? ItemId, int Quantity, string? Notes);

public sealed record VisitReportFeedbackInput(
    string? DoctorFeedback, string? OutcomeCode, bool FollowUpRequired, string? FollowUpNotes);
