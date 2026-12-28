using Diten.CrmService.Application.Common.Models;
using MediatR;

namespace Diten.CrmService.Application.Features.PlannedVisit.Commands;

/// <summary>
/// Creates a plan. TenantId is resolved server-side from the claim and never accepted from a payload. A plan may be
/// born <c>draft</c> or <c>planned</c>; <c>confirmed</c> is reached only through the separate confirm endpoint, where the
/// consent guard runs (D6). Motor-filled slot fields and the derived provenance blocks are NOT inputs — if a client
/// sends them they are ignored (V26); the journey/stage (fields 26/27) are the one exception and DO write into the
/// content-position ref (D10).
/// </summary>
public sealed record CreatePlannedVisitCommand(
    string VisitCode,
    string TargetType,
    Guid TargetId,
    string? PlannedDate,
    string? PlannedStartTime,
    string? PlannedEndTime,
    int? PlannedDurationMinutes,
    string ResourceId,
    string ResourceType,
    string? ResourceDisplayName,
    string? PositionCode,
    Guid? PositionId,
    string VisitPurpose,
    string VisitType,
    string? Objective,
    string? Notes,
    string? BusinessUnit,
    Guid? TerritoryNodeId,
    Guid? TerritoryModelId,
    Guid? CampaignId,
    Guid? ContentEngagementJourneyId,
    Guid? ContentEngagementJourneyStageId,
    string? PlanStatus,
    /// <summary>Plan source. FU01 writes only <c>manual</c> (default); a reserved value is refused (V20).</summary>
    string? Source = null,
    /// <summary>Content-position marker (D10). Optional and validated against the vocabulary; when a strategy chain
    /// default-filled 26/27 the UI passes <c>strategy</c>, otherwise the server treats a rep-entered journey as
    /// <c>manual</c>. A set-outside value is a 400 (AC-CONTENT-3).</summary>
    string? ContentSource = null,
    /// <summary>Snapshot provenance (D10/D11) — NOT validated, NOT an FK, NOT a form field. Kept so the default's origin
    /// and the target's selection origin stay auditable.</summary>
    Guid? StrategyTemplateId = null,
    Guid? SegmentId = null,
    /// <summary>WP-VW-W2 (A3) — a visit made TODAY without a plan: PlannedDate must be today (UTC, else 400
    /// unplanned_visit_today_only), Source = unplanned, born planned. False = the unchanged manual create.</summary>
    bool Unplanned = false,
    /// <summary>WP-VW-W4-FIX-e (§NE 1, additive, last) — an UNPLANNED visit's optional products (at most 5; role promo /
    /// non-promo, none = the first promo, the rest non-promo). They are EXTRA items (<c>rep-extra</c>): the visit has no
    /// plan. Any other create that sends products is a 400 (<c>planned_visit_products_unplanned_only</c>).</summary>
    IReadOnlyList<Diten.CrmService.Application.Features.PlannedVisit.ExtraProducts.PlannedVisitProductInput>? Products = null,
    /// <summary>WP-VW-W4-FIX-g (§NE 1, additive, last) — <c>full</c> (default) | <c>light</c>. Light only with
    /// <see cref="Unplanned"/>, else 400 <c>planned_visit_depth_unplanned_only</c>; unknown is 400
    /// <c>planned_visit_depth_invalid</c>.</summary>
    string? VisitDepth = null)
    : IRequest<Response<Guid>>;
