using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Commands;

/// <summary>SCAN-BUNDLE §4.4 <c>deactivateLabelTemplate</c> (pack §4.6; AC-47) — Active → Inactive; a default stops being the default. Never deleted.</summary>
public sealed record DeactivateLabelTemplateCommand(Guid TemplateId, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<LabelTemplateDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("LifecycleTransition", "LabelTemplate");
    public Guid? CentralAuditEntityId(object? response) => TemplateId;
}
