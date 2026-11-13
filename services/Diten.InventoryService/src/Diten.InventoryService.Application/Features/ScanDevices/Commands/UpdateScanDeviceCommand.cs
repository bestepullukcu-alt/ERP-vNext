using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ScanDevices.Commands;

/// <summary>SCAN-BUNDLE §4.1 <c>updateScanDevice</c> (pack §4.1) — name, warehouse, note; compare-and-set on the device's version.</summary>
public sealed record UpdateScanDeviceCommand(Guid DeviceId, ScanDeviceUpdateInput Device, string IdempotencyKey, int ExpectedVersion)
    : IRequest<Response<ScanDeviceResultDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("Update", "ScanDevice");
    public Guid? CentralAuditEntityId(object? response) => DeviceId;
}
