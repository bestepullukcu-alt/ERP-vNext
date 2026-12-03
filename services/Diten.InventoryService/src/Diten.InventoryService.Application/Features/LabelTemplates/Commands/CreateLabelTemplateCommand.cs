using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.LabelTemplates.Commands;

/// <summary>SCAN-BUNDLE §4.4 <c>createLabelTemplate</c> (pack §4.6, §8.9, §12; AC-47) — a new template is Active; a default takes over its kind's default.</summary>
public sealed record CreateLabelTemplateCommand(LabelTemplateInput Template, string IdempotencyKey)
    : IRequest<Response<LabelTemplateDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("Create", "LabelTemplate");
    public Guid? CentralAuditEntityId(object? response) => Id(Data<LabelTemplateDto>(response)?.TemplateId);
}
