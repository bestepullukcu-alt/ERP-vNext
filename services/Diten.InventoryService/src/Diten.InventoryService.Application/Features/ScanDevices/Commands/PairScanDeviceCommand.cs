using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ScanDevices.Commands;

/// <summary>SCAN-BUNDLE §4.1 <c>pairScanDevice</c> (pack §8.2, AC-3; Q-18) — the one-time pairing code becomes the device key, once.</summary>
public sealed record PairScanDeviceCommand(string? PairingCode, string? InstallationId, string IdempotencyKey)
    : IRequest<Response<ScanDeviceResultDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("Update", "ScanDevice");
    public Guid? CentralAuditEntityId(object? response) => Id(Data<ScanDeviceResultDto>(response)?.Device.DeviceId);

    /// <summary>The pairing code is never printed (CT FIX-01).</summary>
    public override string ToString()
        => $"{nameof(PairScanDeviceCommand)} {{ PairingCode = ***, InstallationId = {InstallationId}, IdempotencyKey = {IdempotencyKey} }}";
}
