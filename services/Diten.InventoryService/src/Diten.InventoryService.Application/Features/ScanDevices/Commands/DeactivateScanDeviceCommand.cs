using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ScanDevices.Commands;

/// <summary>SCAN-BUNDLE §4.1 <c>deactivateScanDevice</c> (pack §8.2) — block an Active device; the reason is required.</summary>
public sealed record DeactivateScanDeviceCommand(Guid DeviceId, string? Reason, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<ScanDeviceResultDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("LifecycleTransition", "ScanDevice");
    public Guid? CentralAuditEntityId(object? response) => DeviceId;
}
