using Diten.BuildingBlocks.CentralAudit;
using Diten.InventoryService.Application.Common.Models;
using Diten.InventoryService.Application.Features.WavePlanning;
using MediatR;

namespace Diten.InventoryService.Application.Features.Waves.Commands;

/// <summary>
/// MOD-0180 DL-3 — one reconcile of an open wave (pack §8.8, §21): the status transition, the <c>OrderCancelled</c> memberships and the
/// exceptions to open or to clear, from what MOD-0178 stores now. Sent ONLY by the maintenance service's reconcile round, in the scope of
/// the wave — there is no HTTP endpoint. It writes only when there is something to write: a round with nothing to do writes no row, no
/// timeline event and no central record.
/// </summary>
public sealed record ReconcileWaveCommand(Guid WaveId) : IRequest<Response<WaveReconcileResultDto>>, ICentralAuditDeclaration
{
    public CentralAuditMetadata CentralAudit => WaveCentralAudit.For("Execute", "Wave");

    public Guid? CentralAuditEntityId(object? response) => WaveId;
}

/// <summary>What the round did for the wave; <see cref="Written"/> is false when nothing was written (also when a concurrent writer won).</summary>
public sealed record WaveReconcileResultDto(bool Written, string Status, int RaisedExceptions, int ClearedExceptions, int CancelledOrders);
