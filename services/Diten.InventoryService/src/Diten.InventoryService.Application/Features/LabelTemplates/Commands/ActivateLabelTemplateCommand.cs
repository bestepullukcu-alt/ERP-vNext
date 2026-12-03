using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Commands;

/// <summary>SCAN-BUNDLE §4.4 <c>activateLabelTemplate</c> (pack §4.6; AC-47) — Inactive → Active (it does not become a default by itself).</summary>
public sealed record ActivateLabelTemplateCommand(Guid TemplateId, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<LabelTemplateDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("LifecycleTransition", "LabelTemplate");
    public Guid? CentralAuditEntityId(object? response) => TemplateId;
}
