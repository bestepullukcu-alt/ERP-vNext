using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Commands;

/// <summary>
/// SCAN-BUNDLE §4.1 <c>overrideScan</c> (pack §8.5) — a supervisor's PIN override of the caller's own scan, sent from the device with the
/// worker's token. The central record names the override; the PIN is in no record.
/// </summary>
public sealed record OverrideScanCommand(Guid ScanId, DeviceCredentials Credentials, OverrideScanInput? Override, string? BodyError, string? IdempotencyKey)
    : IRequest<Response<ScanOverrideResultDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("Execute", "ScanOverride");
    public Guid? CentralAuditEntityId(object? response) => ScanId;
}
