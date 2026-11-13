using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.ScanDevices.Commands;

/// <summary>The heartbeat body as it arrived (draft §4.1 <c>recordDeviceHeartbeat</c>).</summary>
public sealed record DeviceHeartbeatInput(string? AppVersion, int? BatteryPercent);

/// <summary>
/// SCAN-BUNDLE §4.1 <c>recordDeviceHeartbeat</c> (pack §8.2, §21 İ2; AC-20). It carries the central-audit mark like every write command, but
/// files NO central record: it opens no transaction and enlists nothing. No idempotency key and no If-Match.
/// </summary>
public sealed record RecordDeviceHeartbeatCommand(Guid DeviceId, DeviceCredentials Credentials, DeviceHeartbeatInput? Heartbeat, string? BodyError)
    : IRequest<Response<DeviceHeartbeatDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("Update", "ScanDevice");
    public Guid? CentralAuditEntityId(object? response) => DeviceId;
}
