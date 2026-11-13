using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ScanDevices.Commands;

/// <summary>SCAN-BUNDLE §4.1 <c>registerScanDevice</c> (pack §8.2, AC-2) — a new device is always Pending; the key (Direct) or the pairing code (Pairing) is in this one answer.</summary>
public sealed record RegisterScanDeviceCommand(ScanDeviceRegistrationInput Device, string IdempotencyKey)
    : IRequest<Response<ScanDeviceResultDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("Create", "ScanDevice");
    public Guid? CentralAuditEntityId(object? response) => Id(Data<ScanDeviceResultDto>(response)?.Device.DeviceId);
}
