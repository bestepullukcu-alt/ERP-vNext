using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Commands;

/// <summary>SCAN-BUNDLE §4.4 <c>updateLabelTemplate</c> (pack §4.6, §12; AC-47) — name, size, fields, default, note; compare-and-set on the version.</summary>
public sealed record UpdateLabelTemplateCommand(Guid TemplateId, LabelTemplateUpdateInput Template, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<LabelTemplateDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("Update", "LabelTemplate");
    public Guid? CentralAuditEntityId(object? response) => TemplateId;
}
