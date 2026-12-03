using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.LabelPrints.Commands;

/// <summary>
/// SCAN-BUNDLE §4.4 <c>createLabelPrintJob</c> (pack §4.6, §8.9, §21; AC-49, AC-50) — a print job (a reprint included): the job, its PDF and
/// its LBL number. The server draws the PDF; it never reaches a printer (Q-5 = A).
/// </summary>
public sealed record CreateLabelPrintJobCommand(LabelPrintInput Print, string IdempotencyKey)
    : IRequest<Response<LabelPrintJobDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("Create", "LabelPrintJob");
    public Guid? CentralAuditEntityId(object? response) => Id(Data<LabelPrintJobDto>(response)?.JobId);
}
