using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using Diten.InventoryService.Application.Features.Barcode.Services;
using MediatR;
using static Diten.InventoryService.Application.Common.InventoryCentralAudit;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Commands;

/// <summary>
/// SCAN-BUNDLE §4.1 <c>recordScan</c> (pack §8.3; Q-16 = path b: every written scan files one central record). The body travels as it was
/// read (or the reader's error) so that the device identity gate answers 403 BEFORE any shape error answers 400 (pack §8.1).
/// </summary>
public sealed record RecordScanCommand(DeviceCredentials Credentials, RecordScanInput? Scan, string? BodyError, string? IdempotencyKey)
    : IRequest<Response<ScanResultDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("Create", "ScanEvent");
    public Guid? CentralAuditEntityId(object? response) => Id(Data<ScanResultDto>(response)?.ScanId);
}
