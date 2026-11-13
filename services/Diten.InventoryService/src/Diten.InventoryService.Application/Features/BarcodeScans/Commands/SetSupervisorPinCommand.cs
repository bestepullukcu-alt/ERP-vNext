using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.Barcode;
using MediatR;

namespace Diten.InventoryService.Application.Features.BarcodeScans.Commands;

/// <summary>
/// SCAN-BUNDLE §4.1 <c>setSupervisorPin</c> (pack §8.5; Q-4 = A) — the caller sets / changes THEIR OWN PIN; nobody else's can be targeted.
/// The central record carries the dates only — never the PIN or its hash.
/// </summary>
public sealed record SetSupervisorPinCommand(string? Pin, string IdempotencyKey) : IRequest<Response<SupervisorPinDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => BarcodeCentralAudit.For("Update", "SupervisorPin");
    public Guid? CentralAuditEntityId(object? response) => null;

    /// <summary>The PIN is never printed (a log line, an exception text, a debugger — CT FIX-01).</summary>
    public override string ToString() => $"{nameof(SetSupervisorPinCommand)} {{ Pin = ***, IdempotencyKey = {IdempotencyKey} }}";
}
