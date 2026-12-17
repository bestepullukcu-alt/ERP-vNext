using Diten.BuildingBlocks.CentralAudit;
using Diten.CrmService.Application.Common;
using Diten.CrmService.Application.Common.Models;
using Diten.CrmService.Application.Features.PlannedVisit.ExtraProducts;
using MediatR;

namespace Diten.CrmService.Application.Features.PlannedVisit.Commands;

/// <summary>
/// WP-VW-W4-FIX-e (§NE 2) — the ONE narrow write of a visit's EXTRA products (<c>PUT api/crm/planned-visits/{id}/extra-products</c>).
/// <paramref name="Products"/> is the WHOLE extra list; the plan products are never in it and never touched (§0.3). Before
/// the visit starts the list is replaced (add, remove, role, order); while it is in progress it only grows at its end;
/// a draft, finished, reported, cancelled, not-done or archived visit refuses it (§0.7). Audited through the shared
/// central-audit forwarder (AUD-001).
/// </summary>
public sealed record UpdatePlannedVisitExtraProductsCommand(
    Guid PlannedVisitId,
    IReadOnlyList<PlannedVisitProductInput>? Products,
    int? ExpectedVersion) : IRequest<Response<PlannedVisitExtraProductsDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => CrmCentralAudit.Update("PlannedVisit");
    public Guid? CentralAuditEntityId(object? response) => PlannedVisitId;
}

/// <summary>The visit after the write: its new version and its whole product list (plan items first, then the extras).</summary>
public sealed record PlannedVisitExtraProductsDto(
    Guid PlannedVisitId,
    int Version,
    IReadOnlyList<PlannedVisitContentItemDto> ContentItems);
