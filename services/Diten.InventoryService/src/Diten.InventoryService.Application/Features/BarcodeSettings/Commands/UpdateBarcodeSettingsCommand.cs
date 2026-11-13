using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeSettings.Commands;

/// <summary>SCAN-BUNDLE §4.1 <c>updateBarcodeSettings</c> (pack §4.4; AC-22) — the whole company setting; compare-and-set on its version (0 = none yet).</summary>
public sealed record UpdateBarcodeSettingsCommand(BarcodeSettingsInput Settings, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<BarcodeSettingsDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("Update", "BarcodeSettings");
    public Guid? CentralAuditEntityId(object? response) => null;
}
